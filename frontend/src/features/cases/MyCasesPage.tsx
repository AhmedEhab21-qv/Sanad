import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { getApiErrorMessage } from '../../services/errors'
import { getMyCases } from '../../services/caseService'
import type { CaseRecord } from './types'

const caseStatusLabels: Record<string, string> = {
  Draft: 'مسودة',
  PendingReview: 'قيد المراجعة',
  Verified: 'تم التحقق',
  Rejected: 'تحتاج إلى تعديل',
  Paused: 'موقوفة مؤقتًا',
  Withdrawn: 'مسحوبة',
  Closed: 'مكتملة',
}

export function MyCasesPage() {
  const [cases, setCases] = useState<CaseRecord[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    let active = true
    getMyCases()
      .then((result) => {
        if (active) setCases(result)
      })
      .catch((reason: unknown) => {
        if (active) setError(getApiErrorMessage(reason, 'تعذر تحميل الطلبات.'))
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })
    return () => { active = false }
  }, [])

  if (isLoading) return <LoadingIndicator label="جارٍ تحميل الطلبات…" />
  if (error) return <Alert variant="error">{error}</Alert>

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading section-heading">
        <div>
          <h1>طلباتي</h1>
          <p className="muted">تابع حالة طلبات أسرتك وقراراتها.</p>
        </div>
        <Link className="button button--primary" to="/beneficiary/cases/new">
          إنشاء طلب جديد
        </Link>
      </header>

      {cases.length === 0 ? (
        <div className="card card--centered">
          <h2>لا توجد طلبات حتى الآن</h2>
          <p className="muted">يمكنك إنشاء طلب جديد وإكمال بيانات التقييم.</p>
          <Link className="button button--primary" to="/beneficiary/cases/new">
            إنشاء طلب
          </Link>
        </div>
      ) : (
        <div className="card-grid">
          {cases.map((item) => (
            <article className="card card--stack" key={item.id}>
              <div className="section-heading">
                <h2>طلب مساعدة</h2>
                <span className="chip">{caseStatusLabels[item.status] ?? item.status}</span>
              </div>
              <p className="muted">رقم الطلب: <span dir="ltr">{item.id}</span></p>
              <Link className="button button--secondary" to={`/beneficiary/cases/${item.id}`}>
                عرض التفاصيل
              </Link>
            </article>
          ))}
        </div>
      )}
    </section>
  )
}
