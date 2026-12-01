// Keep these values aligned with the approved ERD (PAYOUT / PAYOUTAPPROVAL).
export type PayoutStatus =
  | 'Requested'
  | 'Authorized'
  | 'AuditApproved'
  | 'Returned'
  | 'Executed'
  | 'Failed'

export type PayoutMethod = 'Bank' | 'Wallet' | 'Cash'

export type PayoutApprovalStep = 'ManagerAuthorize' | 'AuditorCheck' | 'TreasurerExecute'

export type PayoutApprovalDecision = 'Approved' | 'Returned'

export interface PayoutApproval {
  id: string
  step: PayoutApprovalStep
  actorId: string
  decision: PayoutApprovalDecision
  comment: string | null
  decidedAt: string
}

// Anonymous by design: only the Case ID is exposed, never family identity.
export interface Payout {
  id: string
  caseId: string
  amount: number
  status: PayoutStatus
  method: PayoutMethod
  reference: string | null
  createdAt: string
  executedAt: string | null
  approvals: PayoutApproval[]
}
