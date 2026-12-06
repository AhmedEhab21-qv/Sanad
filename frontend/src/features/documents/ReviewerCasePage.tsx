import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { Button } from '../../components/Button'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { SelectField } from '../../components/SelectField'
import { getCase, recordCaseApproval } from '../../services/caseService'
import { getApiErrorMessage } from '../../services/errors'
import type { CaseRecord } from '../cases/types'
import { NeedsSection } from '../needs/NeedsSection'
import { DocumentsSection } from './DocumentsSection'

const statusLabels: Record<string, string> = {
  PendingReview: 'قيد المراجعة',
  Verified: 'تم التحقق',
  Rejected: 'تحتاج إلى تعديل',
}

export function ReviewerCasePage() {
  const { caseId = '' } = useParams()
  const [caseRecord, setCaseRecord] = useState<CaseRecord | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [loadError, setLoadError] = useState('')
  const [decision, setDecision] = useState('Approved')
  const [comment, setComment] = useState('')
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  useEffect(() => {
    let active = true
    getCase(caseId)
      .then((result) => {
        if (active) setCaseRecord(result)
      })
      .catch((reason: unknown) => {
        if (active) setLoadError(getApiErrorMessage(reason, 'تعذر تحميل الحالة.'))
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })
    return () => { active = false }
  }, [caseId])

  async function handleDecision(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError('')
    if (decision === 'Rejected' && !comment.trim()) {
      setError('سبب الرفض مطلوب.')
      return
    }
    setIsSubmitting(true)
    try {
      setCaseRecord(await recordCaseApproval(caseId, {
        step: 'DocumentVerification',
        decision,
        comment: comment.trim() || undefined,
      }))
    } catch (reason: unknown) {
      setError(getApiErrorMessage(reason, 'تعذر تسجيل قرار التحقق.'))
    } finally {
      setIsSubmitting(false)
    }
  }

  if (isLoading) return <LoadingIndicator label="جارٍ تحميل الحالة…" />
  if (!caseRecord) return <Alert variant="error">{loadError || 'لم يتم العثور على الحالة.'}</Alert>

  const canDecide = caseRecord.status === 'PendingReview'

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading section-heading">
        <div>
          <h1>التحقق من المستندات</h1>
          <p className="muted">رقم الحالة: <span dir="ltr">{caseRecord.id}</span></p>
        </div>
        <span className="chip">{statusLabels[caseRecord.status] ?? caseRecord.status}</span>
      </header>

      <DocumentsSection caseId={caseId} mode="reviewer" caseStatus={caseRecord.status} />
      <NeedsSection caseId={caseId} mode="reviewer" caseStatus={caseRecord.status} />

      {canDecide ? (
        <section className="card card--stack">
          <h2>قرار التحقق من المستندات</h2>
          <p className="muted">
            يُسجَّل بعد قرار التقييم الميداني. الاعتماد ينقل الحالة إلى «تم التحقق»، والرفض يعيدها للمستفيد.
          </p>
          <form className="stack" onSubmit={handleDecision} noValidate>
            <SelectField
              id="verificationDecision"
              label="القرار"
              value={decision}
              onChange={setDecision}
              placeholder="اختر القرار"
              options={[
                { value: 'Approved', label: 'اعتماد التحقق' },
                { value: 'Rejected', label: 'رفض مع سبب' },
              ]}
              required
            />
            <div className="form-field">
              <label htmlFor="verificationComment">
                {decision === 'Rejected' ? 'سبب الرفض' : 'ملاحظة (اختياري)'}
              </label>
              <textarea
                id="verificationComment"
                value={comment}
                maxLength={1000}
                onChange={(event) => setComment(event.target.value)}
              />
            </div>
            {error && <Alert variant="error">{error}</Alert>}
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting ? 'جارٍ التسجيل…' : 'حفظ القرار'}
            </Button>
          </form>
        </section>
      ) : (
        <Alert variant="info">تم تسجيل قرار التحقق، أو أن الحالة لم تعد قيد المراجعة.</Alert>
      )}

      <Link to="/reviewer/cases" className="button button--ghost">العودة إلى القائمة</Link>
    </section>
  )
}