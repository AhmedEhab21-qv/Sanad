export interface ScoringRuleSet {
  id: string
  version: number
  weightFinancial: number
  weightSocial: number
  weightHealth: number
  weightEducation: number
  povertyThreshold: number
  waitLambda: number
  waitMaxDays: number
  pointTablesJson: string
  isActive: boolean
  createdById: string
  createdAt: string
}

export interface CreateScoringRuleSetRequest {
  weightFinancial: number
  weightSocial: number
  weightHealth: number
  weightEducation: number
  povertyThreshold: number
  waitLambda: number
  waitMaxDays: number
  pointTablesJson: string
}