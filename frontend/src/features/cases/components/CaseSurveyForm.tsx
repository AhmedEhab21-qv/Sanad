import { useState, type FormEvent } from 'react'
import { getApiErrorMessage } from '../../../services/errors'
import { Button } from '../../../components/Button'
import { FormField } from '../../../components/FormField'
import { SelectField } from '../../../components/SelectField'
import { housingTypeOptions, isHousingType } from '../types'
import type { CaseSurvey } from '../types'

type SurveyDraft = Omit<CaseSurvey, 'caseId' | 'housingType' | 'monthlyIncome' | 'monthlyRent' | 'familySize' |
  'childrenUnder6' | 'chronicIllnessCount' | 'monthlyMedicalSpend' | 'schoolAgeChildren' |
  'childrenInSchool'> & {
    housingType: CaseSurvey['housingType'] | ''
    monthlyIncome: string
    monthlyRent: string
    familySize: string
    childrenUnder6: string
    chronicIllnessCount: string
    monthlyMedicalSpend: string
    schoolAgeChildren: string
    childrenInSchool: string
  }

const emptySurvey: SurveyDraft = {
  monthlyIncome: '',
  monthlyRent: '',
  familySize: '',
  housingType: '',
  providerStatus: '',
  childrenUnder6: '',
  chronicIllnessCount: '',
  disabilitySeverity: '',
  monthlyMedicalSpend: '',
  schoolAgeChildren: '',
  childrenInSchool: '',
  homeCondition: '',
}

const fromSurvey = (survey?: CaseSurvey | null): SurveyDraft => survey ? {
  monthlyIncome: String(survey.monthlyIncome),
  monthlyRent: String(survey.monthlyRent),
  familySize: String(survey.familySize),
  housingType: survey.housingType,
  providerStatus: survey.providerStatus,
  childrenUnder6: String(survey.childrenUnder6),
  chronicIllnessCount: String(survey.chronicIllnessCount),
  disabilitySeverity: survey.disabilitySeverity,
  monthlyMedicalSpend: String(survey.monthlyMedicalSpend),
  schoolAgeChildren: String(survey.schoolAgeChildren),
  childrenInSchool: String(survey.childrenInSchool),
  homeCondition: survey.homeCondition,
} : emptySurvey

export function CaseSurveyForm({
  initialSurvey,
  submitLabel,
  isSubmitting,
  onSubmit,
}: {
  initialSurvey?: CaseSurvey | null
  submitLabel: string
  isSubmitting: boolean
  onSubmit: (survey: CaseSurvey) => Promise<void>
}) {
  const [draft, setDraft] = useState(() => fromSurvey(initialSurvey))
  const [error, setError] = useState('')
  const update = (patch: Partial<SurveyDraft>) => setDraft((current) => ({ ...current, ...patch }))

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    if (!isHousingType(draft.housingType)) {
      setError('اختر نوع السكن من القائمة.')
      return
    }
    if (Number(draft.familySize) < 1) {
      setError('يجب أن يكون عدد أفراد الأسرة واحدًا على الأقل.')
      return
    }
    if (
      Number(draft.monthlyIncome) < 0 ||
      Number(draft.monthlyRent) < 0 ||
      Number(draft.childrenUnder6) < 0 ||
      Number(draft.chronicIllnessCount) < 0 ||
      Number(draft.monthlyMedicalSpend) < 0 ||
      Number(draft.schoolAgeChildren) < 0 ||
      Number(draft.childrenInSchool) < 0
    ) {
      setError('لا يمكن إدخال قيم سالبة.')
      return
    }
    if (Number(draft.childrenInSchool) > Number(draft.schoolAgeChildren)) {
      setError('لا يمكن أن يتجاوز عدد الأطفال الملتحقين بالتعليم عدد الأطفال في سن الدراسة.')
      return
    }

    try {
      await onSubmit({
        monthlyIncome: Number(draft.monthlyIncome),
        monthlyRent: Number(draft.monthlyRent),
        familySize: Number(draft.familySize),
        housingType: draft.housingType,
        providerStatus: draft.providerStatus,
        childrenUnder6: Number(draft.childrenUnder6),
        chronicIllnessCount: Number(draft.chronicIllnessCount),
        disabilitySeverity: draft.disabilitySeverity,
        monthlyMedicalSpend: Number(draft.monthlyMedicalSpend),
        schoolAgeChildren: Number(draft.schoolAgeChildren),
        childrenInSchool: Number(draft.childrenInSchool),
        homeCondition: draft.homeCondition,
      })
    } catch (reason: unknown) {
      setError(getApiErrorMessage(reason, 'تعذر حفظ بيانات التقييم. حاول مرة أخرى.'))
    }
  }

  return (
    <form className="stack" onSubmit={handleSubmit}>
      {error && <p className="field-error" role="alert">{error}</p>}
      <section className="card card--stack">
        <h2>الدخل والسكن</h2>
        <p className="muted">استخدم قيمًا غير سالبة، واختر نوع السكن من القائمة.</p>
        <div className="form-grid">
          <FormField id="monthlyIncome" label="الدخل الشهري" type="number" min={0} step={0.01} value={draft.monthlyIncome} onChange={(monthlyIncome) => update({ monthlyIncome })} required />
          <FormField id="monthlyRent" label="الإيجار الشهري" type="number" min={0} step={0.01} value={draft.monthlyRent} onChange={(monthlyRent) => update({ monthlyRent })} required />
          <FormField id="familySize" label="عدد أفراد الأسرة" type="number" min={1} step={1} value={draft.familySize} onChange={(familySize) => update({ familySize })} required />
          <SelectField
            id="housingType"
            label="نوع السكن"
            value={draft.housingType}
            onChange={(housingType) => {
              if (housingType === '' || isHousingType(housingType)) {
                update({ housingType })
              }
            }}
            options={housingTypeOptions}
            placeholder="اختر نوع السكن"
            hint="اختر إحدى القيم المعتمدة للطلب."
            required
          />
          <FormField id="homeCondition" label="حالة المنزل" value={draft.homeCondition} onChange={(homeCondition) => update({ homeCondition })} maxLength={500} hint="صف حالة المنزل باختصار." required />
          <FormField id="providerStatus" label="حالة المُعيل" value={draft.providerStatus} onChange={(providerStatus) => update({ providerStatus })} maxLength={100} hint="اكتب وصفًا مختصرًا لحالة المُعيل." required />
        </div>
      </section>

      <section className="card card--stack">
        <h2>الصحة والتعليم</h2>
        <p className="muted">يجب ألا يتجاوز عدد الأطفال الملتحقين بالتعليم عدد الأطفال في سن الدراسة.</p>
        <div className="form-grid">
          <FormField id="childrenUnder6" label="الأطفال دون ٦ سنوات" type="number" min={0} step={1} value={draft.childrenUnder6} onChange={(childrenUnder6) => update({ childrenUnder6 })} required />
          <FormField id="chronicIllnessCount" label="عدد حالات الأمراض المزمنة" type="number" min={0} step={1} value={draft.chronicIllnessCount} onChange={(chronicIllnessCount) => update({ chronicIllnessCount })} required />
          <FormField id="disabilitySeverity" label="درجة الإعاقة" value={draft.disabilitySeverity} onChange={(disabilitySeverity) => update({ disabilitySeverity })} maxLength={100} hint="اكتب وصفًا مختصرًا، أو أدخل «لا يوجد»." required />
          <FormField id="monthlyMedicalSpend" label="المصروفات الطبية الشهرية" type="number" min={0} step={0.01} value={draft.monthlyMedicalSpend} onChange={(monthlyMedicalSpend) => update({ monthlyMedicalSpend })} required />
          <FormField id="schoolAgeChildren" label="الأطفال في سن الدراسة" type="number" min={0} step={1} value={draft.schoolAgeChildren} onChange={(schoolAgeChildren) => update({ schoolAgeChildren })} required />
          <FormField id="childrenInSchool" label="الأطفال الملتحقون بالتعليم" type="number" min={0} step={1} value={draft.childrenInSchool} onChange={(childrenInSchool) => update({ childrenInSchool })} required />
        </div>
      </section>
      <Button type="submit" disabled={isSubmitting}>
        {isSubmitting ? 'جارٍ الحفظ…' : submitLabel}
      </Button>
    </form>
  )
}
