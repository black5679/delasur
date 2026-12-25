import axios, { type AxiosInstance, type AxiosRequestConfig } from 'axios'
import { Cookies } from 'react-cookie'
import { AUTH_COOKIE_KEY, AUTH_REMEMBER_COOKIE_KEY } from '@/helpers/constants'

const cookies = new Cookies()
let refreshRequest: Promise<string> | null = null

// ✅ Crear instancia base
const httpClient: AxiosInstance = axios.create({
  baseURL: `${import.meta.env.VITE_API_URL || 'http://localhost:5000'}/api`,
  headers: {
    'Content-Type': 'application/json',
  },
  withCredentials: true, // Permite envío de cookies si el backend lo requiere
})

// ✅ Interceptor para añadir token en headers
httpClient.interceptors.request.use(
  (config) => {
    const session = cookies.get(AUTH_COOKIE_KEY)
    if (session) {
      config.headers.Authorization = `Bearer ${session}`
    }
    return config
  },
  (error) => Promise.reject(error)
)

// ✅ Interceptor de respuesta (manejo de errores global)
httpClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config as (AxiosRequestConfig & { _retry?: boolean }) | undefined
    const requestUrl = originalRequest?.url ?? ''
    const isAuthEndpoint = requestUrl.endsWith('/users/login') || requestUrl.endsWith('/users/refresh')

    if (error.response?.status === 401 && originalRequest && !originalRequest._retry && !isAuthEndpoint) {
      originalRequest._retry = true
      try {
        refreshRequest ??= httpClient.post<{ accessToken: string }>('/users/refresh')
          .then(response => response.data.accessToken)
          .finally(() => { refreshRequest = null })
        const accessToken = await refreshRequest
        const rememberMe = cookies.get(AUTH_REMEMBER_COOKIE_KEY) === '1'
        cookies.set(AUTH_COOKIE_KEY, accessToken, {
          path: '/',
          sameSite: 'strict',
          ...(rememberMe ? { maxAge: 60 * 60 * 24 * 7 } : {}),
        })
        originalRequest.headers = {
          ...originalRequest.headers,
          Authorization: `Bearer ${accessToken}`,
        }
        return httpClient.request(originalRequest)
      } catch {
        cookies.remove(AUTH_COOKIE_KEY, { path: '/' })
        cookies.remove(AUTH_REMEMBER_COOKIE_KEY, { path: '/' })
        window.location.href = '/sign-in'
      }
    } else if (error.response?.status === 401 && !isAuthEndpoint) {
      cookies.remove(AUTH_COOKIE_KEY, { path: '/' })
      cookies.remove(AUTH_REMEMBER_COOKIE_KEY, { path: '/' })
      window.location.href = '/sign-in'
    }
    return Promise.reject(error)
  }
)

// ✅ Helper simple con tipado
function HttpClient() {
  return {
    get: <T = unknown>(url: string, config?: AxiosRequestConfig) => httpClient.get<T>(url, config),
    post: <T = unknown>(url: string, data?: any, config?: AxiosRequestConfig) => httpClient.post<T>(url, data, config),
    put: <T = unknown>(url: string, data?: any, config?: AxiosRequestConfig) => httpClient.put<T>(url, data, config),
    patch: <T = unknown>(url: string, data?: any, config?: AxiosRequestConfig) => httpClient.patch<T>(url, data, config),
    delete: <T = unknown>(url: string, config?: AxiosRequestConfig) => httpClient.delete<T>(url, config),
  }
}

export default HttpClient()
