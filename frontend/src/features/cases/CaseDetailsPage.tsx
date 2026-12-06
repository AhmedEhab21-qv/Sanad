import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { Button } from '../../components/Button'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { getApiErrorMessage } from '../../services/errors'
import {
  getCase,
  returnCaseToDraft,
  submitCase,
  updateCaseSurvey,
  withdrawCase,
} from '../../services/caseService'
import { CaseSurveyForm } from './components/CaseSurveyForm'
import { getHousingTypeLabel } from './types'
import type { CaseRecord, CaseSurvey } from './types'
import { DocumentsSection } from '../documents/DocumentsSection'

const statusLabels: Record<string, string> = {
  Draft: 'مسودة',
  PendingReview: 'قيد المراجعة',
  Verified: 'تم التحقق',
  Rejected: 'تحتاج إلى تعديل',
  Paused: 'موقوف مؤقتًا',
  Withdrawn: 'مسحوب',
  Closed: 'مكتمل',
}

const decisionLabels: Record<string, string> = {
  Approved: 'مقبول',
  Rejected: 'مرفوض',
}

const dateTime = (value: string) => new Date(value).toLocaleString('ar-EG')

export function CaseDetailsPage() {
  const { caseId = '' } = useParams()
  const [caseRecord, setCaseRecord] = useState<CaseRecord | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [isEditingSurvey, setIsEditingSurvey] = useState(false)
  const [isConfirmingWithdraw, setIsConfirmingWithdraw] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    let active = true
    getCase(caseId)
      .then((result) => {
        if (active) setCaseRecord(result)
      })
      .catch((reason: unknown) => {
        if (active) setError(getApiErrorMessage(reason, 'تعذر تحميل بيانات الطلب.'))
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })
    return () => { active = false }
  }, [caseId])

  const runAction = async (action: () => Promise<CaseRecord>) => {
    setError('')
    setIsSubmitting(true)
    try {
      setCaseRecord(await action())
      setIsEditingSurvey(false)
      setIsConfirmingWithdraw(false)
    } catch (reason: unknown) {
      setError(getApiErrorMessage(reason, 'تعذر تنفيذ الإجراء. حاول مرة أخرى.'))
    } finally {
      setIsSubmitting(false)
    }
  }

  if (isLoading) return <LoadingIndicator label="جارٍ تحميل الطلب…" />
  if (error && !caseRecord) return <Alert variant="error">{error}</Alert>
  if (!caseRecord) return <Alert variant="error">لم يتم العثور على الطلب.</Alert>

  const canWithdraw = !['Draft', 'Closed', 'Withdrawn'].includes(caseRecord.status)

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading section-heading">
        <div>
          <h1>تفاصيل الطلب</h1>
          <p className="muted">رقم الطلب: <span dir="ltr">{caseRecord.id}</span></p>
        </div>
        <span className="chip">{statusLabels[caseRecord.status] ?? caseRecord.status}</span>
      </header>

      {error && <Alert variant="error">{error}</Alert>}

      <section className="card card--stack" aria-labelledby="case-status-heading">
        <h2 id="case-status-heading">حالة الطلب</h2>
        <dl className="details">
          <div><dt>الحالة الحالية</dt><dd>{statusLabels[caseRecord.status] ?? caseRecord.status}</dd></div>
          {caseRecord.submittedAt && <div><dt>تاريخ التقديم</dt><dd>{dateTime(caseRecord.submittedAt)}</dd></div>}
          {caseRecord.verifiedAt && <div><dt>تاريخ التحقق</dt><dd>{dateTime(caseRecord.verifiedAt)}</dd></div>}
        </dl>
        <div className="row">
          {caseRecord.status === 'Draft' && (
            <>
              <Button variant="secondary" onClick={() => setIsEditingSurvey((current) => !current)}>
                {isEditingSurvey ? 'إلغاء التعديل' : 'تعديل بيانات التقييم'}
              </Button>
              <Button disabled={isSubmitting} onClick={() => void runAction(() => submitCase(caseId))}>
                إرسال للمراجعة
              </Button>
            </>
          )}
          {caseRecord.status === 'Rejected' && (
            <Button disabled={isSubmitting} onClick={() => void runAction(() => returnCaseToDraft(caseId))}>
              إعادة الطلب للتعديل
            </Button>
          )}
          {canWithdraw && !isConfirmingWithdraw && (
            <Button variant="ghost" onClick={() => setIsConfirmingWithdraw(true)}>
              سحب الطلب
            </Button>
          )}
        </div>
        {isConfirmingWithdraw && (
          <div className="confirmation-panel" role="alertdialog" aria-labelledby="withdraw-heading">
            <h3 id="withdraw-heading">تأكيد سحب الطلب</h3>
            <p>لن تتمكن من إعادة فتح الطلب بعد سحبه. هل تريد المتابعة؟</p>
            <div className="row">
              <Button
                variant="ghost"
                disabled={isSubmitting}
                onClick={() => setIsConfirmingWithdraw(false)}
              >
                إلغاء
              </Button>
              <Button
                variant="secondary"
                disabled={isSubmitting}
                onClick={() => void runAction(() => withdrawCase(caseId))}
              >
                تأكيد السحب
              </Button>
            </div>
          </div>
        )}
      </section>

      {isEditingSurvey && caseRecord.status === 'Draft' && (
        <section className="card card--stack">
          <h2>تعديل بيانات التقييم</h2>
          <CaseSurveyForm
            initialSurvey={caseRecord.survey}
            submitLabel="حفظ التعديلات"
            isSubmitting={isSubmitting}
            onSubmit={(survey: CaseSurvey) => runAction(() => updateCaseSurvey(caseId, survey))}
          />
        </section>
      )}

      {caseRecord.survey && (
        <section className="card card--stack">
          <h2>بيانات التقييم</h2>
          <dl className="details">
            <div><dt>الدخل الشهري</dt><dd>{caseRecord.survey.monthlyIncome.toLocaleString('ar-EG')}</dd></div>
            <div><dt>الإيجار الشهري</dt><dd>{caseRecord.survey.monthlyRent.toLocaleString('ar-EG')}</dd></div>
            <div><dt>عدد أفراد الأسرة</dt><dd>{caseRecord.survey.familySize}</dd></div>
            <div><dt>نوع السكن</dt><dd>{getHousingTypeLabel(caseRecord.survey.housingType)}</dd></div>
            <div><dt>حالة المُعيل</dt><dd>{caseRecord.survey.providerStatus}</dd></div>
            <div><dt>الأطفال دون ٦ سنوات</dt><dd>{caseRecord.survey.childrenUnder6}</dd></div>
            <div><dt>حالات الأمراض المزمنة</dt><dd>{caseRecord.survey.chronicIllnessCount}</dd></div>
            <div><dt>درجة الإعاقة</dt><dd>{caseRecord.survey.disabilitySeverity}</dd></div>
            <div><dt>المصروفات الطبية الشهرية</dt><dd>{caseRecord.survey.monthlyMedicalSpend.toLocaleString('ar-EG')}</dd></div>
            <div><dt>الأطفال في سن الدراسة</dt><dd>{caseRecord.survey.schoolAgeChildren}</dd></div>
            <div><dt>الأطفال الملتحقون بالتعليم</dt><dd>{caseRecord.survey.childrenInSchool}</dd></div>
            <div><dt>حالة المنزل</dt><dd>{caseRecord.survey.homeCondition}</dd></div>
          </dl>
        </section>
      )}

      <section className="card card--stack">
        <h2>سجل الحالة</h2>
        {caseRecord.statusHistory?.length ? (
          <ol className="timeline">
            {caseRecord.statusHistory.map((entry) => (
              <li key={entry.id}>
                <strong>
                  {statusLabels[entry.fromStatus] ?? entry.fromStatus}
                  {' ← '}
                  {statusLabels[entry.toStatus] ?? entry.toStatus}
                </strong>
                <time dateTime={entry.changedAt}>{dateTime(entry.changedAt)}</time>
                {entry.reason && <p>{entry.reason}</p>}
              </li>
            ))}
          </ol>
        ) : (
          <p className="muted">لا توجد تغييرات مسجلة بعد.</p>
        )}
      </section>

      <section className="card card--stack">
        <h2>قرارات المراجعة</h2>
        {caseRecord.approvals?.length ? (
          <ul className="approval-list">
            {caseRecord.approvals.map((approval) => (
              <li key={approval.id}>
                <strong>{approval.step}</strong>
                <span className="chip">{decisionLabels[approval.decision] ?? approval.decision}</span>
                <time dateTime={approval.decidedAt}>{dateTime(approval.decidedAt)}</time>
                {approval.comment && <p>{approval.comment}</p>}
              </li>
            ))}
          </ul>
        ) : (
          <p className="muted">لا توجد قرارات مراجعة مسجلة بعد.</p>
        )}
      </section>
      <DocumentsSection caseId={caseId} mode="beneficiary" caseStatus={caseRecord.status} />
      <Link to="/beneficiary/cases" className="button button--ghost">العودة إلى طلباتي</Link>
    </section>
  )
}
