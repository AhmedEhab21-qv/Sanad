import { useEffect, useState } from 'react'
import type { FormEvent } from 'react'
import { Alert } from '../../components/Alert'
import { Button } from '../../components/Button'
import { FormField } from '../../components/FormField'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { getApiErrorMessage } from '../../services/errors'
import { createRuleSet, listRuleSets } from '../../services/scoringService'
import type { ScoringRuleSet } from '../../types/scoring'

// Source defaults from the requirements (provisional, not approved by the lead).
const initialForm = {
  weightFinancial: '0.35',
  weightSocial: '0.25',
  weightHealth: '0.25',
  weightEducation: '0.15',
  povertyThreshold: '2000',
  waitLambda: '0.30',
  waitMaxDays: '60',
  pointTablesJson: '{}',
}

type FormState = typeof initialForm
type FormErrors = Partial<Record<keyof FormState, string>>

function validate(form: FormState): FormErrors {
  const errors: FormErrors = {}
  const weightKeys = ['weightFinancial', 'weightSocial', 'weightHealth', 'weightEducation'] as const

  let sum = 0
  for (const key of weightKeys) {
    const value = Number(form[key])
    if (form[key].trim() === '' || Number.isNaN(value) || value < 0 || value > 1) {
      errors[key] = 'يجب أن يكون الرقم بين 0 و1.'
    } else {
      sum += value
    }
  }

  if (Object.keys(errors).length === 0 && Math.abs(sum - 1) > 0.00001) {
    errors.weightFinancial = 'مجموع الأوزان الأربعة يجب أن يساوي 1.00.'
  }

  const threshold = Number(form.povertyThreshold)
  if (Number.isNaN(threshold) || threshold <= 0) {
    errors.povertyThreshold = 'يجب أن تكون القيمة أكبر من صفر.'
  }

  const lambda = Number(form.waitLambda)
  if (Number.isNaN(lambda) || lambda < 0 || lambda > 9.9999) {
    errors.waitLambda = 'يجب أن تكون القيمة بين 0 و9.9999.'
  }

  const days = Number(form.waitMaxDays)
  if (!Number.isInteger(days) || days < 1) {
    errors.waitMaxDays = 'يجب أن يكون عدداً صحيحاً لا يقل عن 1.'
  }

  try {
    const parsed: unknown = JSON.parse(form.pointTablesJson)
    if (parsed === null || typeof parsed !== 'object' || Array.isArray(parsed)) {
      errors.pointTablesJson = 'يجب أن تكون القيمة كائن JSON.'
    }
  } catch {
    errors.pointTablesJson = 'صيغة JSON غير صحيحة.'
  }

  return errors
}

export function ScoringRulesPage() {
  const [ruleSets, setRuleSets] = useState<ScoringRuleSet[]>([])
  const [form, setForm] = useState<FormState>(initialForm)
  const [errors, setErrors] = useState<FormErrors>({})
  const [loadError, setLoadError] = useState('')
  const [submitError, setSubmitError] = useState('')
  const [successMessage, setSuccessMessage] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)

  async function loadRuleSets() {
    try {
      setRuleSets(await listRuleSets())
      setLoadError('')
    } catch (reason: unknown) {
      setLoadError(getApiErrorMessage(reason, 'تعذر تحميل قواعد التقييم.'))
    } finally {
      setIsLoading(false)
    }
  }

  useEffect(() => {
    void loadRuleSets()
  }, [])

  function handleChange(key: keyof FormState, value: string) {
    setForm((current) => ({ ...current, [key]: value }))
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSuccessMessage('')
    setSubmitError('')

    const found = validate(form)
    setErrors(found)
    if (Object.keys(found).length > 0) {
      return
    }

    setIsSaving(true)
    try {
      const created = await createRuleSet({
        weightFinancial: Number(form.weightFinancial),
        weightSocial: Number(form.weightSocial),
        weightHealth: Number(form.weightHealth),
        weightEducation: Number(form.weightEducation),
        povertyThreshold: Number(form.povertyThreshold),
        waitLambda: Number(form.waitLambda),
        waitMaxDays: Number(form.waitMaxDays),
        pointTablesJson: form.pointTablesJson,
      })
      setSuccessMessage(`تم حفظ الإصدار رقم ${created.version} وتفعيله.`)
      await loadRuleSets()
    } catch (reason: unknown) {
      setSubmitError(getApiErrorMessage(reason, 'تعذر حفظ قواعد التقييم.'))
    } finally {
      setIsSaving(false)
    }
  }

  return (
    <section className="page">
      <div className="page-heading">
        <h1>قواعد التقييم</h1>
        <p className="muted">كل حفظ ينشئ إصداراً جديداً ويُفعَّل، ويبقى إصدار واحد فقط نشطاً.</p>
      </div>

      <form className="card card--stack" onSubmit={handleSubmit} noValidate>
        <h2 className="card__title">إصدار جديد</h2>

        <FormField id="weightFinancial" label="وزن العامل المالي" value={form.weightFinancial}
          onChange={(v) => handleChange('weightFinancial', v)} error={errors.weightFinancial} required />
        <FormField id="weightSocial" label="وزن العامل الاجتماعي" value={form.weightSocial}
          onChange={(v) => handleChange('weightSocial', v)} error={errors.weightSocial} required />
        <FormField id="weightHealth" label="وزن العامل الصحي" value={form.weightHealth}
          onChange={(v) => handleChange('weightHealth', v)} error={errors.weightHealth} required />
        <FormField id="weightEducation" label="وزن عامل التعليم والسكن" value={form.weightEducation}
          onChange={(v) => handleChange('weightEducation', v)} error={errors.weightEducation} required />
        <FormField id="povertyThreshold" label="حد الفقر للفرد شهرياً" value={form.povertyThreshold}
          onChange={(v) => handleChange('povertyThreshold', v)} error={errors.povertyThreshold} required />
        <FormField id="waitLambda" label="أقصى زيادة لوقت الانتظار" value={form.waitLambda}
          onChange={(v) => handleChange('waitLambda', v)} error={errors.waitLambda} required />
        <FormField id="waitMaxDays" label="أقصى عدد أيام انتظار" value={form.waitMaxDays}
          onChange={(v) => handleChange('waitMaxDays', v)} error={errors.waitMaxDays} required />
        <FormField id="pointTablesJson" label="جداول النقاط (JSON)" value={form.pointTablesJson}
          onChange={(v) => handleChange('pointTablesJson', v)} error={errors.pointTablesJson} required />

        {submitError && <Alert variant="error">{submitError}</Alert>}
        {successMessage && <Alert variant="success">{successMessage}</Alert>}

        <Button type="submit" disabled={isSaving}>
          {isSaving ? 'جارٍ الحفظ…' : 'حفظ كإصدار جديد'}
        </Button>
      </form>

      <div className="card">
        <h2 className="card__title">الإصدارات</h2>
        {isLoading ? (
          <LoadingIndicator label="جارٍ التحميل…" />
        ) : loadError ? (
          <Alert variant="error">{loadError}</Alert>
        ) : ruleSets.length === 0 ? (
          <Alert variant="info">لا توجد قواعد تقييم بعد. احفظ أول إصدار.</Alert>
        ) : (
          <div className="table-scroll">
            <table className="data-table">
              <thead>
                <tr>
                  <th>الإصدار</th>
                  <th>مالي</th>
                  <th>اجتماعي</th>
                  <th>صحي</th>
                  <th>تعليم</th>
                  <th>حد الفقر</th>
                  <th>الحالة</th>
                </tr>
              </thead>
              <tbody>
                {ruleSets.map((item) => (
                  <tr key={item.id}>
                    <td>{item.version}</td>
                    <td>{item.weightFinancial}</td>
                    <td>{item.weightSocial}</td>
                    <td>{item.weightHealth}</td>
                    <td>{item.weightEducation}</td>
                    <td>{item.povertyThreshold}</td>
                    <td>{item.isActive ? 'نشط' : 'غير نشط'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </section>
  )
}