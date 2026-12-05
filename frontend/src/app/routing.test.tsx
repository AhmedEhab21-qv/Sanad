import { screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { renderApp } from '../test/test-utils'

describe('routing', () => {
  it('redirects an unauthenticated user from the home page to login', async () => {
    renderApp(['/'])

    expect(await screen.findByRole('heading', { name: 'تسجيل الدخول' })).toBeInTheDocument()
  })

  it('requires authentication for the manager route', async () => {
    renderApp(['/manager'])

    expect(await screen.findByRole('heading', { name: 'تسجيل الدخول' })).toBeInTheDocument()
  })

  it('sends an incomplete beneficiary to family onboarding', async () => {
    renderApp(['/beneficiary/cases'], {
      email: 'beneficiary@example.test',
      roles: ['Beneficiary'],
      expiresAtUtc: new Date().toISOString(),
      isOnboardingComplete: false,
    })

    expect(await screen.findByRole('heading', { name: 'إكمال بيانات الأسرة' })).toBeInTheDocument()
  })
})
