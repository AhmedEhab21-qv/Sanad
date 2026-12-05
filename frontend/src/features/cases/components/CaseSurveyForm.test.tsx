import { fireEvent, render, screen, within } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import { CaseSurveyForm } from './CaseSurveyForm'
import type { CaseSurvey } from '../types'

const initialSurvey: CaseSurvey = {
  monthlyIncome: 2000,
  monthlyRent: 500,
  familySize: 3,
  housingType: 'Owned',
  providerStatus: 'يعمل',
  childrenUnder6: 0,
  chronicIllnessCount: 0,
  disabilitySeverity: 'لا يوجد',
  monthlyMedicalSpend: 0,
  schoolAgeChildren: 2,
  childrenInSchool: 3,
  homeCondition: 'جيدة',
}

describe('CaseSurveyForm', () => {
  it('offers only the API housing type values with Arabic labels', () => {
    render(
      <CaseSurveyForm
        initialSurvey={initialSurvey}
        submitLabel="حفظ"
        isSubmitting={false}
        onSubmit={vi.fn(async () => {})}
      />,
    )

    const housingType = screen.getByRole('combobox', { name: 'نوع السكن' })
    expect(within(housingType).getAllByRole('option').map((option) => option.getAttribute('value')))
      .toEqual(['', 'Owned', 'Rented', 'NoStableHousing'])
    expect(within(housingType).getAllByRole('option').map((option) => option.textContent))
      .toEqual(['اختر نوع السكن', 'مملوك', 'إيجار', 'لا يوجد سكن مستقر'])
  })

  it('shows an Arabic validation message when school attendance exceeds school-age children', async () => {
    const onSubmit = vi.fn(async () => {})
    render(
      <CaseSurveyForm
        initialSurvey={initialSurvey}
        submitLabel="حفظ"
        isSubmitting={false}
        onSubmit={onSubmit}
      />,
    )

    fireEvent.click(screen.getByRole('button', { name: 'حفظ' }))

    expect(await screen.findByRole('alert'))
      .toHaveTextContent('لا يمكن أن يتجاوز عدد الأطفال الملتحقين بالتعليم عدد الأطفال في سن الدراسة.')
    expect(onSubmit).not.toHaveBeenCalled()
  })
})
