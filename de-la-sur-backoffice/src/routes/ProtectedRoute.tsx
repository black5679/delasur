// src/routes/ProtectedRoute.tsx
import { Navigate } from 'react-router-dom'
import { useAuthContext } from '@/context/useAuthContext'
import type { ReactNode } from 'react'
import type { UserRole } from '@/types/user'

type Props = {
  children: ReactNode
  requiredRoles?: UserRole[]
}

export default function ProtectedRoute({ children, requiredRoles }: Props) {
  const { isAuthenticated, user } = useAuthContext()

  if (!isAuthenticated) {
    return <Navigate to="/sign-in" replace />
  }

  if (requiredRoles?.length) {
    if (!user) return null
    if (!requiredRoles.some(role => user.roles.includes(role))) {
      return <Navigate to="/dashboard" replace />
    }
  }

  return children
}
