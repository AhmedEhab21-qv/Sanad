export const documentTypes = ['ID', 'BirthCert', 'Income', 'Medical', 'Housing'] as const
export type DocumentType = (typeof documentTypes)[number]

export interface CaseDocument {
  id: string
  caseId: string
  type: string
  status: string
  fileHash: string
  uploadedById: string
  uploadedAt: string
  reviewedById?: string | null
  reviewedAt?: string | null
  rejectionReason?: string | null
}