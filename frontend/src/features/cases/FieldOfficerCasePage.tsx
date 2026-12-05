import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { Button } from '../../components/Button'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { getApiErrorMessage } from '../../services/errors'
import { getCase, recordCaseApproval, updateCaseSurvey } from '../../services/caseService'
import { SelectField } from '../../components/SelectField'
import { CaseSurveyForm } from './components/CaseSurveyForm'
import { getHousingTypeLabel } from './types'
import type { CaseRecord, CaseSurvey } from './types'

export function FieldOfficerCasePage() {
  const { caseId = '' } = useParams()
  const [caseRecord, setCaseRecord] = useState<CaseRecord | null>(null)
  const [decision, setDecision] = useState('Approved')
  const [comment, setComment] = useState('')
  const [isEditing, setIsEditing] = useState(false)
  const [isLoading, setIsLoading] = useState(true)
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [error, setError] = useState('')

  const refresh = useCallback(async () => {
    setCaseRecord(await getCase(caseId))
  }, [caseId])

  useEffect(() => {
    let active = true
    getCase(caseId)
      .then((result) => {
        if (active) setCaseRecord(result)
      })
      .catch((reason: unknown) => {
        if (active) setError(getApiErrorMessage(reason, 'تعذر تحميل بيانات التقييم.'))
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })
    return () => { active = false }
  }, [caseId])

  const handleUpdateSurvey = async (survey: CaseSurvey) => {
    setError('')
    setIsSubmitting(true)
    try {
      setCaseRecord(await updateCaseSurvey(caseId, survey))
      setIsEditing(false)
    } finally {
      setIsSubmitting(false)
    }
  }

  const handleApproval = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    if (decision === 'Rejected' && !comment.trim()) {
      setError('سبب الرفض مطلوب.')
      return
    }

    setError('')
    setIsSubmitting(true)
    try {
      await recordCaseApproval(caseId, { step: 'FieldAssessment', decision, comment: comment.trim() })
      await refresh()
    } catch (reason: unknown) {
      setError(getApiErrorMessage(reason, 'تعذر تسجيل قرار التقييم.'))
    } finally {
      setIsSubmitting(false)
    }
  }

  if (isLoading) return <LoadingIndicator label="جارٍ تحميل الحالة…" />
  if (!caseRecord) return <Alert variant="error">{error || 'لم يتم العثور على الحالة.'}</Alert>

  const assessmentComplete = caseRecord.approvals?.some(
    (approval) => approval.step === 'FieldAssessment',
  ) ?? false
  const canAssess = caseRecord.status === 'PendingReview' && !assessmentComplete

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading">
        <h1>التقييم الميداني</h1>
        <p className="muted">رقم الحالة: <span dir="ltr">{caseRecord.id}</span></p>
        <p className="muted">لا تُعرض بيانات الهوية أو الاتصال في هذه الشاشة.</p>
      </header>

      {error && <Alert variant="error">{error}</Alert>}
      {caseRecord.survey && (
        <section className="card card--stack">
          <h2>بيانات التقييم غير التعريفية</h2>
          {isEditing && canAssess ? (
            <CaseSurveyForm
              initialSurvey={caseRecord.survey}
              submitLabel="حفظ التقييم"
              isSubmitting={isSubmitting}
              onSubmit={handleUpdateSurvey}
            />
          ) : (
            <>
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
              {canAssess && (
                <Button variant="secondary" onClick={() => setIsEditing(true)}>
                  تعديل بيانات التقييم
                </Button>
              )}
            </>
          )}
        </section>
      )}

      {canAssess && (
        <section className="card card--stack">
          <h2>قرار التقييم الميداني</h2>
          <form className="stack" onSubmit={handleApproval}>
            <SelectField
              id="fieldDecision"
              label="القرار"
              value={decision}
              onChange={setDecision}
              placeholder="اختر القرار"
              options={[
                { value: 'Approved', label: 'اعتماد التقييم' },
                { value: 'Rejected', label: 'رفض مع سبب' },
              ]}
              required
            />
            <div className="form-field">
              <label htmlFor="fieldComment">{decision === 'Rejected' ? 'سبب الرفض' : 'ملاحظة (اختياري)'}</label>
              <textarea
                id="fieldComment"
                value={comment}
                maxLength={1000}
                onChange={(event) => setComment(event.target.value)}
                required={decision === 'Rejected'}
              />
            </div>
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting ? 'جارٍ تسجيل القرار…' : 'حفظ القرار'}
            </Button>
          </form>
        </section>
      )}
      {!canAssess && <Alert>تم تسجيل التقييم أو أن الحالة لم تعد متاحة للتقييم.</Alert>}
      <Link to="/field-officer/cases" className="button button--ghost">العودة إلى قائمة الحالات</Link>
    </section>
  )
}
