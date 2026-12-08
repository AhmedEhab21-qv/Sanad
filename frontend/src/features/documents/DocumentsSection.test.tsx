import { cleanup, render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { listDocuments, uploadDocument, verifyDocument } from '../../services/documentService'
import type { CaseDocument } from '../../types/documents'
import { DocumentsSection } from './DocumentsSection'

vi.mock('../../services/documentService', () => ({
  listDocuments: vi.fn(),
  uploadDocument: vi.fn(),
  verifyDocument: vi.fn(),
  rejectDocument: vi.fn(),
  openDocumentFile: vi.fn(),
}))

const baseDocument: CaseDocument = {
  id: 'd1',
  caseId: 'c1',
  type: 'Income',
  status: 'Draft',
  fileHash: 'abc',
  uploadedById: 'u1',
  uploadedAt: '2026-12-05T10:00:00Z',
}

describe('DocumentsSection', () => {
  beforeEach(() => {
    vi.mocked(listDocuments).mockResolvedValue([baseDocument])
  })

  afterEach(() => {
    cleanup()
    vi.clearAllMocks()
  })

  it('shows the rejection reason to the beneficiary', async () => {
    vi.mocked(listDocuments).mockResolvedValue([
      { ...baseDocument, status: 'Rejected', rejectionReason: 'صورة غير واضحة' },
    ])

    render(<DocumentsSection caseId="c1" mode="beneficiary" caseStatus="Draft" />)

    expect(await screen.findByText('صورة غير واضحة')).toBeTruthy()
  })

  it('rejects a file with a disallowed extension before uploading', async () => {
    const user = userEvent.setup({ applyAccept: false })
    render(<DocumentsSection caseId="c1" mode="beneficiary" caseStatus="Draft" />)

    await screen.findByText('بانتظار المراجعة')
    await user.upload(screen.getByLabelText('الملف'), new File(['x'], 'virus.exe'))
    await user.click(screen.getByRole('button', { name: 'رفع المستند' }))

    expect(await screen.findByText('يُسمح فقط بملفات PDF أو JPG أو PNG.')).toBeTruthy()
    expect(uploadDocument).not.toHaveBeenCalled()
  })

  it('lets the reviewer verify a pending document', async () => {
    const user = userEvent.setup()
    vi.mocked(verifyDocument).mockResolvedValue({ ...baseDocument, status: 'Verified' })

    render(<DocumentsSection caseId="c1" mode="reviewer" caseStatus="PendingReview" />)

    await user.click(await screen.findByRole('button', { name: 'اعتماد' }))

    await waitFor(() => expect(verifyDocument).toHaveBeenCalledWith('d1'))
  })

  it('requires a reason before rejecting a document', async () => {
    const user = userEvent.setup()
    render(<DocumentsSection caseId="c1" mode="reviewer" caseStatus="PendingReview" />)

    await user.click(await screen.findByRole('button', { name: 'رفض' }))
    await user.click(screen.getByRole('button', { name: 'تأكيد الرفض' }))

    expect(await screen.findByText('سبب الرفض مطلوب.')).toBeTruthy()
  })

  it('hides upload and review actions when the case is not editable', async () => {
    render(<DocumentsSection caseId="c1" mode="beneficiary" caseStatus="PendingReview" />)

    await screen.findByText('بانتظار المراجعة')
    expect(screen.queryByRole('button', { name: 'رفع المستند' })).toBeNull()
  })
})