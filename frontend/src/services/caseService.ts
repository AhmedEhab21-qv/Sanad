import type { ApiResponse } from '../types/api'
import type {
  CaseApprovalRequest,
  CaseRecord,
  CaseRequest,
  CaseSurvey,
} from '../features/cases/types'
import { unwrapApiResponse } from './apiResponse'
import { api } from './api'

export async function getMyCases(): Promise<CaseRecord[]> {
  const { data } = await api.get<ApiResponse<CaseRecord[]>>('/cases/me')
  return unwrapApiResponse(data, 'تعذر تحميل الطلبات.')
}

export async function getStaffCases(page = 1, pageSize = 20): Promise<CaseRecord[]> {
  const { data } = await api.get<ApiResponse<CaseRecord[]>>('/cases', {
    params: { page, pageSize },
  })
  return unwrapApiResponse(data, 'تعذر تحميل قائمة الحالات.')
}

export async function getCase(id: string): Promise<CaseRecord> {
  const { data } = await api.get<ApiResponse<CaseRecord>>(`/cases/${id}`)
  return unwrapApiResponse(data, 'تعذر تحميل بيانات الطلب.')
}

export async function createCase(request: CaseRequest): Promise<CaseRecord> {
  const { data } = await api.post<ApiResponse<CaseRecord>>('/cases', request)
  return unwrapApiResponse(data, 'تعذر إنشاء الطلب.')
}

export async function updateCaseSurvey(id: string, survey: CaseSurvey): Promise<CaseRecord> {
  const { data } = await api.put<ApiResponse<CaseRecord>>(`/cases/${id}/survey`, { survey })
  return unwrapApiResponse(data, 'تعذر حفظ بيانات التقييم.')
}

export async function submitCase(id: string): Promise<CaseRecord> {
  const { data } = await api.post<ApiResponse<CaseRecord>>(`/cases/${id}/submit`)
  return unwrapApiResponse(data, 'تعذر إرسال الطلب.')
}

export async function returnCaseToDraft(id: string): Promise<CaseRecord> {
  const { data } = await api.post<ApiResponse<CaseRecord>>(`/cases/${id}/return-to-draft`)
  return unwrapApiResponse(data, 'تعذر إعادة الطلب للتعديل.')
}

export async function withdrawCase(id: string, comment?: string): Promise<CaseRecord> {
  const { data } = await api.post<ApiResponse<CaseRecord>>(`/cases/${id}/withdraw`, { comment })
  return unwrapApiResponse(data, 'تعذر سحب الطلب.')
}

export async function recordCaseApproval(
  id: string,
  request: CaseApprovalRequest,
): Promise<CaseRecord> {
  const { data } = await api.post<ApiResponse<CaseRecord>>(`/cases/${id}/approvals`, request)
  return unwrapApiResponse(data, 'تعذر تسجيل قرار المراجعة.')
}
