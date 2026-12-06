export const familyGenderOptions = [
  { value: 'ذكر', label: 'ذكر' },
  { value: 'أنثى', label: 'أنثى' },
] as const

export type FamilyGender = typeof familyGenderOptions[number]['value']

export function isFamilyGender(value: string): value is FamilyGender {
  return familyGenderOptions.some((option) => option.value === value)
}

export const familyRelationOptions = [
  { value: 'ابن', label: 'ابن' },
  { value: 'ابنة', label: 'ابنة' },
  { value: 'زوج', label: 'زوج' },
  { value: 'زوجة', label: 'زوجة' },
  { value: 'أخ', label: 'أخ' },
  { value: 'أخت', label: 'أخت' },
  { value: 'أب', label: 'أب' },
  { value: 'أم', label: 'أم' },
] as const

export type FamilyRelation = typeof familyRelationOptions[number]['value']

export function isFamilyRelation(value: string): value is FamilyRelation {
  return familyRelationOptions.some((option) => option.value === value)
}

export interface FamilyMember {
  id: string
  familyId: string
  fullName: string
  nationalId: string
  birthDate: string
  gender: string
  relation: string
  isProvider: boolean
}

export interface Family {
  id: string
  headFullName: string
  address: string
  phone: string
  governorate: string
  createdAt: string
  members: FamilyMember[]
}

export interface FamilySummary {
  id: string
  governorate: string
  createdAt: string
  memberCount: number
  isActive: boolean
}

export interface FamilyMemberRequest {
  fullName: string
  nationalId: string
  birthDate: string
  gender: FamilyGender | ''
  relation: FamilyRelation | ''
  isProvider: boolean
}

export interface CreateFamilyRequest {
  headFullName: string
  address: string
  phone: string
  governorate: string
  members: FamilyMemberRequest[]
}
