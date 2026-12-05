import { FormField } from '../../../components/FormField'
import { SelectField } from '../../../components/SelectField'
import {
  familyGenderOptions,
  familyRelationOptions,
  isFamilyGender,
  isFamilyRelation,
} from '../types'
import type { FamilyMemberRequest } from '../types'

const maxBirthDate = new Date().toISOString().slice(0, 10)

export function FamilyMemberFields({
  member,
  idPrefix,
  onChange,
  onRemove,
}: {
  member: FamilyMemberRequest
  idPrefix: string
  onChange: (member: FamilyMemberRequest) => void
  onRemove?: () => void
}) {
  const update = (patch: Partial<FamilyMemberRequest>) => onChange({ ...member, ...patch })

  return (
    <fieldset className="card card--stack family-member-fields">
      <legend>بيانات فرد الأسرة</legend>
      <div className="form-grid">
        <FormField
          id={`${idPrefix}-fullName`}
          label="الاسم الكامل"
          value={member.fullName}
          onChange={(fullName) => update({ fullName })}
          maxLength={200}
          required
        />
        <FormField
          id={`${idPrefix}-nationalId`}
          label="الرقم القومي"
          value={member.nationalId}
          onChange={(nationalId) => update({ nationalId })}
          inputMode="numeric"
          maxLength={14}
          pattern="[23][0-9]{13}"
          hint="أدخل 14 رقمًا، ويجب أن يبدأ الرقم بـ2 أو 3."
          required
        />
        <FormField
          id={`${idPrefix}-birthDate`}
          label="تاريخ الميلاد"
          type="date"
          value={member.birthDate}
          onChange={(birthDate) => update({ birthDate })}
          max={maxBirthDate}
          required
        />
        <SelectField
          id={`${idPrefix}-gender`}
          label="الجنس"
          value={member.gender}
          onChange={(gender) => {
            if (gender === '' || isFamilyGender(gender)) {
              update({ gender })
            }
          }}
          placeholder="اختر الجنس"
          options={familyGenderOptions}
          required
        />
        <SelectField
          id={`${idPrefix}-relation`}
          label="صلة القرابة"
          value={member.relation}
          onChange={(relation) => {
            if (relation === '' || isFamilyRelation(relation)) {
              update({ relation })
            }
          }}
          placeholder="اختر صلة القرابة"
          options={familyRelationOptions}
          hint="اختر صلة القرابة برب الأسرة."
          required
        />
      </div>
      <label className="checkbox-field">
        <input
          type="checkbox"
          checked={member.isProvider}
          onChange={(event) => update({ isProvider: event.target.checked })}
        />
        <span>فرد مُعيل للأسرة</span>
      </label>
      {onRemove && (
        <button type="button" className="button button--ghost button--sm" onClick={onRemove}>
          حذف هذا الفرد
        </button>
      )}
    </fieldset>
  )
}
