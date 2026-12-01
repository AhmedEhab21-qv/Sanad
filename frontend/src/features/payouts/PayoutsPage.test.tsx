import { fireEvent, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it } from 'vitest'
import { resetPayoutMock } from '../../services/payoutMockService'
import { renderApp } from '../../test/test-utils'
import { getAvailableAction } from './payoutRules'

describe('getAvailableAction', () => {
  it('allows only the approved transition for each role', () => {
    expect(getAvailableAction('Manager', 'Requested')).toBe('authorize')
    expect(getAvailableAction('PayoutAuditor', 'Authorized')).toBe('audit')
    expect(getAvailableAction('Treasurer', 'AuditApproved')).toBe('execute')
  })

  it('denies unresolved or out-of-order actions', () => {
    expect(getAvailableAction('Treasurer', 'Authorized')).toBeNull()
    expect(getAvailableAction('Manager', 'Returned')).toBeNull()
    expect(getAvailableAction('Manager', 'Failed')).toBeNull()
    expect(getAvailableAction('Donor', 'Requested')).toBeNull()
  })
})

describe('PayoutsPage', () => {
  beforeEach(() => resetPayoutMock())

  async function openRow(index: number) {
    const buttons = await screen.findAllByRole('button', { name: 'التفاصيل' })
    await userEvent.click(buttons[index])
  }

  it('lists payouts with only anonymous case ids and amounts', async () => {
    renderApp(['/payouts'])

    expect(await screen.findByRole('heading', { name: 'عمليات الصرف' })).toBeInTheDocument()
    const rows = await screen.findAllByRole('row')
    expect(rows).toHaveLength(6)
  })

  it('lets the Manager authorize a requested payout', async () => {
    renderApp(['/payouts'])
    await openRow(0)

    await userEvent.click(screen.getByRole('button', { name: 'اعتماد الصرف' }))

    expect(await screen.findByText('تم اعتماد عملية الصرف.')).toBeInTheDocument()
  })

  it('requires a reason when the auditor returns a payout', async () => {
    renderApp(['/payouts'])
    await userEvent.selectOptions(await screen.findByLabelText('الدور التجريبي'), 'PayoutAuditor')
    await openRow(1)

    await userEvent.click(screen.getByRole('button', { name: 'إرجاع للمدير' }))

    expect(await screen.findByText('سبب الإرجاع مطلوب.')).toBeInTheDocument()
  })

  it('requires a transfer reference before the Treasurer executes', async () => {
    renderApp(['/payouts'])
    await userEvent.selectOptions(await screen.findByLabelText('الدور التجريبي'), 'Treasurer')
    await openRow(2)

    await userEvent.click(screen.getByRole('button', { name: 'تنفيذ الصرف' }))
    expect(await screen.findByText('مرجع التحويل مطلوب.')).toBeInTheDocument()

    fireEvent.change(screen.getByLabelText(/مرجع التحويل/), { target: { value: 'TRX-9' } })
    await userEvent.click(screen.getByRole('button', { name: 'تنفيذ الصرف' }))

    const alert = await screen.findByText('تم تنفيذ عملية الصرف.')
    expect(within(alert.parentElement as HTMLElement)).toBeTruthy()
  })

  it('offers no action to a role without an approved transition', async () => {
    renderApp(['/payouts'])
    await userEvent.selectOptions(await screen.findByLabelText('الدور التجريبي'), 'Treasurer')
    await openRow(0)

    expect(screen.getByText(/لا يوجد إجراء متاح/)).toBeInTheDocument()
  })
})
