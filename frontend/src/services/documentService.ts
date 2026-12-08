import type { ApiResponse } from '../types/api'
import type { CaseDocument } from '../types/documents'
import { api } from './api'
import { unwrapApiResponse } from './apiResponse'

export async function listDocuments(caseId: string): Promise<CaseDocument[]> {
  const { data } = await api.get<ApiResponse<CaseDocument[]>>(`/documents/cases/${caseId}`)
  return unwrapApiResponse(data, 'تعذر تحميل المستندات.')
}

export async function uploadDocument(caseId: string, type: string, file: File): Promise<CaseDocument> {
  const form = new FormData()
  form.append('type', type)
  form.append('file', file)
  // Let the browser set the multipart boundary.
  const { data } = await api.post<ApiResponse<CaseDocument>>(`/documents/cases/${caseId}`, form, {
    headers: { 'Content-Type': undefined },
  })
  return unwrapApiResponse(data, 'تعذر رفع المستند.')
}

export async function verifyDocument(id: string): Promise<CaseDocument> {
  const { data } = await api.post<ApiResponse<CaseDocument>>(`/documents/${id}/verify`)
  return unwrapApiResponse(data, 'تعذر اعتماد المستند.')
}

export async function rejectDocument(id: string, reason: string): Promise<CaseDocument> {
  const { data } = await api.post<ApiResponse<CaseDocument>>(`/documents/${id}/reject`, { reason })
  return unwrapApiResponse(data, 'تعذر رفض المستند.')
}

// The file endpoint needs the bearer token, so fetch it as a blob and open it.
export async function openDocumentFile(id: string): Promise<void> {
  const tab = window.open('', '_blank')
  try {
    const response = await api.get<Blob>(`/documents/${id}/file`, { responseType: 'blob' })
    const url = URL.createObjectURL(response.data)
    if (tab) {
      tab.location.href = url
    } else {
      window.open(url, '_blank')
    }
    setTimeout(() => URL.revokeObjectURL(url), 60_000)
  } catch (reason) {
    tab?.close()
    throw reason
  }
}