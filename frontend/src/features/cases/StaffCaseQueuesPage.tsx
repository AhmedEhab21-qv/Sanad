import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { getApiErrorMessage } from '../../services/errors'
import { getStaffCases } from '../../services/caseService'
import type { CaseRecord } from './types'

const statusLabels: Record<string, string> = {
  Draft: 'مسودة',
  PendingReview: 'قيد المراجعة',
  Verified: 'تم التحقق',
  Rejected: 'تحتاج إلى تعديل',
  Paused: 'موقوف مؤقتًا',
  Withdrawn: 'مسحوب',
  Closed: 'مكتمل',
}

function CaseQueue({ isFieldOfficer }: { isFieldOfficer: boolean }) {
  const [cases, setCases] = useState<CaseRecord[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    let active = true
    getStaffCases()
      .then((result) => {
        if (active) setCases(result)
      })
      .catch((reason: unknown) => {
        if (active) setError(getApiErrorMessage(reason, 'تعذر تحميل قائمة الحالات.'))
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })
    return () => { active = false }
  }, [])

  if (isLoading) return <LoadingIndicator label="جارٍ تحميل قائمة الحالات…" />
  if (error) return <Alert variant="error">{error}</Alert>

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading">
        <h1>{isFieldOfficer ? 'قائمة التقييم الميداني' : 'قائمة التحقق من المستندات'}</h1>
        <p className="muted">
          {isFieldOfficer
            ? 'تظهر بيانات التقييم غير التعريفية فقط.'
            : 'تعرض هذه القائمة حالة الطلب فقط؛ تفاصيل المستندات وقراراتها تتطلب تكامل Module 2.'}
        </p>
      </header>

      {cases.length === 0 ? (
        <div className="card card--centered"><h2>لا توجد حالات في قائمة العمل</h2></div>
      ) : (
        <div className="card-grid">
          {cases.map((item) => (
            <article className="card card--stack" key={item.id}>
              <div className="section-heading">
                <h2>حالة للمراجعة</h2>
                <span className="chip">{statusLabels[item.status] ?? item.status}</span>
              </div>
              <p>رقم الحالة: <span dir="ltr">{item.id}</span></p>
              {item.submittedAt && (
                <p className="muted">تاريخ التقديم: {new Date(item.submittedAt).toLocaleDateString('ar-EG')}</p>
              )}
                         {isFieldOfficer ? (
                <div className="row">
                  <Link className="button button--secondary" to={`/field-officer/cases/${item.id}`}>
                    فتح التقييم
                  </Link>
                  <Link className="button button--ghost" to={`/field-officer/cases/${item.id}/needs`}>
                    الاحتياجات الخاصة
                  </Link>
                </div>
              ) : (
                <Link className="button button--secondary" to={`/reviewer/cases/${item.id}`}>
                  فتح للمراجعة
                </Link>
              )}
            </article>
          ))}
        </div>
      )}
    </section>
  )
}

export function FieldOfficerQueuePage() {
  return <CaseQueue isFieldOfficer />
}

export function DocumentReviewerQueuePage() {
  return <CaseQueue isFieldOfficer={false} />
}
