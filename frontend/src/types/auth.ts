export interface LoginResponse {
  token: string
  expiresAtUtc: string
  refreshToken: string
  refreshTokenExpiresAtUtc: string
  email: string
  roles: string[]
  isOnboardingComplete: boolean
}

export interface AuthenticatedUser {
  email: string
  roles: string[]
  expiresAtUtc: string
  isOnboardingComplete: boolean
}

export interface CurrentUser {
  id: string
  email: string
  roles: string[]
}

export interface RegistrationResponse {
  email: string
  accountType: string
  requiresEmailVerification: boolean
  requiresFamilyOnboarding: boolean
}
