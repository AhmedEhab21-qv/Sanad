import type { ApiResponse } from '../types/api'
import type {
  CreateFamilyRequest,
  Family,
  FamilyMember,
  FamilyMemberRequest,
  FamilySummary,
} from '../features/families/types'
import { unwrapApiResponse } from './apiResponse'
import { api } from './api'

export async function getMyFamily(): Promise<Family> {
  const { data } = await api.get<ApiResponse<Family>>('/families/me')
  return unwrapApiResponse(data, 'تعذر تحميل بيانات الأسرة.')
}

export async function completeFamilyOnboarding(request: CreateFamilyRequest): Promise<Family> {
  const { data } = await api.post<ApiResponse<Family>>('/families', request)
  return unwrapApiResponse(data, 'تعذر حفظ بيانات الأسرة.')
}

export async function addFamilyMember(request: FamilyMemberRequest): Promise<FamilyMember> {
  const { data } = await api.post<ApiResponse<FamilyMember>>('/families/me/members', request)
  return unwrapApiResponse(data, 'تعذر إضافة فرد الأسرة.')
}

export async function getFamilySummaries(page = 1, pageSize = 20): Promise<FamilySummary[]> {
  const { data } = await api.get<ApiResponse<FamilySummary[]>>('/families', {
    params: { page, pageSize },
  })
  return unwrapApiResponse(data, 'تعذر تحميل قائمة الأسر.')
}

export async function getFamily(id: string): Promise<Family> {
  const { data } = await api.get<ApiResponse<Family>>(`/families/${id}`)
  return unwrapApiResponse(data, 'تعذر تحميل بيانات الأسرة.')
}

export async function deactivateFamily(id: string, reason: string): Promise<Family> {
  const { data } = await api.patch<ApiResponse<Family>>(`/families/${id}/deactivate`, { reason })
  return unwrapApiResponse(data, 'تعذر إيقاف حساب الأسرة.')
}
