export interface SpecificNeed {
  id: string
  caseId: string
  description: string
  category: string
  estimatedPrice: number
  fundedAmount: number
  status: string
  partialAssistanceSuitable?: boolean | null
  partialAssistanceReason?: string | null
  createdAt: string
}

export interface CreateNeedRequest {
  description: string
  category: string
  estimatedPrice: number
}

export interface PartialAssistanceRequest {
  suitable: boolean
  reason: string
}