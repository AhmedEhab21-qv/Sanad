import { Navigate, Outlet } from 'react-router-dom'
import { AppRoles } from '../../types/roles'
import { useAuth } from './authContext'

export function CompletedOnboardingRoute() {
  const { user } = useAuth()

  if (user?.roles.includes(AppRoles.Beneficiary) && !user.isOnboardingComplete) {
    return <Navigate to="/onboarding/family" replace />
  }

  return <Outlet />
}
