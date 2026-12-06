import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { getCase } from '../../services/caseService'
import { getApiErrorMessage } from '../../services/errors'
import type { CaseRecord } from '../cases/types'
import { NeedsSection } from './NeedsSection'

export function FieldOfficerNeedsPage() {
  const { caseId = '' } = useParams()
  const [caseRecord, setCaseRecord] = useState<CaseRecord | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    let active = true
    getCase(caseId)
      .then((result) => {
        if (active) setCaseRecord(result)
      })
      .catch((reason: unknown) => {
        if (active) setError(getApiErrorMessage(reason, 'تعذر تحميل الحالة.'))
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })
    return () => { active = false }
  }, [caseId])

  if (isLoading) return <LoadingIndicator label="جارٍ تحميل الحالة…" />
  if (!caseRecord) return <Alert variant="error">{error || 'لم يتم العثور على الحالة.'}</Alert>

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading">
        <h1>الاحتياجات الخاصة</h1>
        <p className="muted">رقم الحالة: <span dir="ltr">{caseRecord.id}</span></p>
        <p className="muted">لا تُعرض بيانات الهوية أو الاتصال في هذه الشاشة.</p>
      </header>

      <NeedsSection caseId={caseId} mode="officer" caseStatus={caseRecord.status} />

      <Link to={`/field-officer/cases/${caseId}`} className="button button--ghost">العودة إلى التقييم</Link>
    </section>
  )
}