
import { createContext, useContext, useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import type { ChildrenType } from '../types/component-props'
import { useCookies } from 'react-cookie'
import { AUTH_COOKIE_KEY, AUTH_REMEMBER_COOKIE_KEY } from '@/helpers/constants'
import { usersApi } from '@/helpers/api/users.api'
import type { CurrentUser } from '@/types/user'

export type AuthContextType = {
  token: string | undefined
  isAuthenticated: boolean
  user: CurrentUser | null
  saveSession: (session: string, rememberMe: boolean) => void
  removeSession: () => Promise<void>
}

const AuthContext = createContext<AuthContextType | undefined>(undefined)

export function useAuthContext() {
  const context = useContext(AuthContext)
  if (context === undefined) {
    throw new Error('useAuthContext must be used within an AuthProvider')
  }
  return context
}

export function AuthProvider({ children }: ChildrenType) {
  const navigate = useNavigate()

  const [cookies, setCookie, removeCookie] = useCookies([AUTH_COOKIE_KEY, AUTH_REMEMBER_COOKIE_KEY]);

  const getSession = (): string | undefined => {
    const fetchedCookie = cookies[AUTH_COOKIE_KEY]
    if (!fetchedCookie) return
    else return fetchedCookie
  }

  const [token, setToken] = useState<string | undefined>(getSession())
  const [user, setUser] = useState<CurrentUser | null>(null)

  useEffect(() => {
    if (!token) return
    let active = true
    void usersApi.getCurrent()
      .then(response => { if (active) setUser(response.data) })
      .catch(() => {
        if (!active) return
        removeCookie(AUTH_COOKIE_KEY, { path: '/' })
        setToken(undefined)
        setUser(null)
        navigate('/sign-in')
      })
    return () => { active = false }
  }, [navigate, removeCookie, token])

  const saveSession = (user: string, rememberMe: boolean) => {
    const persistentOptions = rememberMe ? { maxAge: 60 * 60 * 24 * 7 } : {}
    setCookie(AUTH_COOKIE_KEY, user, { path: '/', sameSite: 'strict', ...persistentOptions })
    if (rememberMe) {
      setCookie(AUTH_REMEMBER_COOKIE_KEY, '1', { path: '/', sameSite: 'strict', ...persistentOptions })
    } else {
      removeCookie(AUTH_REMEMBER_COOKIE_KEY, { path: '/' })
    }
    setToken(user)
    setUser(null)
  }

  const removeSession = async () => {
    try {
      await usersApi.logout()
    } catch {
      // Local logout must still complete if the API is unavailable.
    }
    removeCookie(AUTH_COOKIE_KEY, { path: '/' })
    removeCookie(AUTH_REMEMBER_COOKIE_KEY, { path: '/' })
    setToken(undefined)
    setUser(null)
    navigate('/sign-in')
  }

  return (
    <AuthContext.Provider
      value={{
        token,
        isAuthenticated: !!token,
        user,
        saveSession,
        removeSession,
      }}>
      {children}
    </AuthContext.Provider>
  )
}
