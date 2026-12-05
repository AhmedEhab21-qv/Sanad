export const housingTypeOptions = [
  { value: 'Owned', label: 'مملوك' },
  { value: 'Rented', label: 'إيجار' },
  { value: 'NoStableHousing', label: 'لا يوجد سكن مستقر' },
] as const

export type HousingType = typeof housingTypeOptions[number]['value']

export function isHousingType(value: string): value is HousingType {
  return housingTypeOptions.some((option) => option.value === value)
}

export function getHousingTypeLabel(value: string): string {
  return housingTypeOptions.find((option) => option.value === value)?.label ?? value
}

export interface CaseSurvey {
  caseId?: string
  monthlyIncome: number
  monthlyRent: number
  familySize: number
  housingType: HousingType
  providerStatus: string
  childrenUnder6: number
  chronicIllnessCount: number
  disabilitySeverity: string
  monthlyMedicalSpend: number
  schoolAgeChildren: number
  childrenInSchool: number
  homeCondition: string
}

export interface CaseApproval {
  id: string
  step: string
  decision: string
  comment?: string | null
  decidedAt: string
}

export interface CaseStatusChange {
  id: string
  fromStatus: string
  toStatus: string
  reason?: string | null
  changedAt: string
}

export interface CaseRecord {
  id: string
  familyId?: string | null
  status: string
  submittedAt?: string | null
  verifiedAt?: string | null
  pausedDays: number
  survey?: CaseSurvey | null
  approvals?: CaseApproval[] | null
  statusHistory?: CaseStatusChange[] | null
}

export interface CaseRequest {
  survey: CaseSurvey
}

export interface CaseApprovalRequest {
  step: string
  decision: string
  comment?: string
}
