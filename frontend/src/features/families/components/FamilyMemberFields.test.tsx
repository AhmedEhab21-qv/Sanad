import { screen, within, render } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import { FamilyMemberFields } from './FamilyMemberFields'
import { familyGenderOptions, familyRelationOptions } from '../types'

describe('FamilyMemberFields', () => {
  it('limits gender to the Arabic male and female choices', () => {
    render(
      <FamilyMemberFields
        member={{
          fullName: '',
          nationalId: '',
          birthDate: '',
          gender: '',
          relation: '',
          isProvider: false,
        }}
        idPrefix="member-0"
        onChange={vi.fn()}
      />,
    )

    const gender = screen.getByRole('combobox', { name: 'الجنس' })
    expect(within(gender).getAllByRole('option').map((option) => option.textContent))
      .toEqual(['اختر الجنس', ...familyGenderOptions.map((option) => option.label)])
  })

  it('limits relationship to the approved family choices', () => {
    render(
      <FamilyMemberFields
        member={{
          fullName: '',
          nationalId: '',
          birthDate: '',
          gender: '',
          relation: '',
          isProvider: false,
        }}
        idPrefix="member-0"
        onChange={vi.fn()}
      />,
    )

    const relation = screen.getByRole('combobox', { name: 'صلة القرابة' })
    expect(within(relation).getAllByRole('option').map((option) => option.textContent))
      .toEqual(['اختر صلة القرابة', ...familyRelationOptions.map((option) => option.label)])
  })
})
