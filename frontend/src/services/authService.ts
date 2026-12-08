import type { ApiResponse } from '../types/api'
import type { AuthenticatedUser, LoginResponse, RegistrationResponse } from '../types/auth'
import type { AppRole } from '../types/roles'
import { api } from './api'
import { clearAccessToken, setAccessToken } from './authStorage'

export async function register(
  email: string,
  password: string,
  accountType: Extract<AppRole, 'Beneficiary' | 'Donor'>,
): Promise<RegistrationResponse> {
  const { data } = await api.post<ApiResponse<RegistrationResponse>>('/auth/register', {
    email,
    password,
    accountType,
  })

  if (!data.succeeded || !data.data) {
    throw new Error(data.message ?? 'تعذر إنشاء الحساب.')
  }

  return data.data
}

export async function login(email: string, password: string): Promise<AuthenticatedUser> {
  const { data } = await api.post<ApiResponse<LoginResponse>>('/auth/login', { email, password })

  if (!data.succeeded || !data.data) {
    throw new Error(data.message ?? 'تعذر تسجيل الدخول. حاول مرة أخرى.')
  }

  setAccessToken(data.data.token)
  return {
    email: data.data.email,
    roles: [...data.data.roles],
    expiresAtUtc: data.data.expiresAtUtc,
    isOnboardingComplete: data.data.isOnboardingComplete,
  }
}

export function logout(): void {
  clearAccessToken()
}
