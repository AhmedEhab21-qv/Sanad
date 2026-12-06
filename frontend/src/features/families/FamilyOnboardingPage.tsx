import { useState, type FormEvent } from 'react'
import { Navigate, useNavigate } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { Button } from '../../components/Button'
import { FormField } from '../../components/FormField'
import { getApiErrorMessage } from '../../services/errors'
import { completeFamilyOnboarding } from '../../services/familyService'
import { useAuth } from '../auth/authContext'
import { FamilyMemberFields } from './components/FamilyMemberFields'
import type { FamilyMemberRequest } from './types'

const createEmptyMember = (): FamilyMemberRequest => ({
  fullName: '',
  nationalId: '',
  birthDate: '',
  gender: '',
  relation: '',
  isProvider: false,
})

export function FamilyOnboardingPage() {
  const navigate = useNavigate()
  const { markOnboardingComplete, user } = useAuth()
  const [headFullName, setHeadFullName] = useState('')
  const [address, setAddress] = useState('')
  const [phone, setPhone] = useState('')
  const [governorate, setGovernorate] = useState('')
  const [members, setMembers] = useState([{ key: 'member-0', data: createEmptyMember() }])
  const [nextMemberKey, setNextMemberKey] = useState(1)
  const [error, setError] = useState('')
  const [isSubmitting, setIsSubmitting] = useState(false)

  if (user?.isOnboardingComplete) {
    return <Navigate to="/beneficiary/cases" replace />
  }

  const updateMember = (index: number, member: FamilyMemberRequest) => {
    setMembers((current) => current.map((item, currentIndex) =>
      currentIndex === index ? { ...item, data: member } : item))
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    setIsSubmitting(true)

    try {
      await completeFamilyOnboarding({
        headFullName,
        address,
        phone,
        governorate,
        members: members.map((item) => item.data),
      })
      markOnboardingComplete()
      navigate('/beneficiary/cases', { replace: true })
    } catch (reason: unknown) {
      setError(getApiErrorMessage(reason, 'تعذر حفظ بيانات الأسرة. راجع البيانات وحاول مرة أخرى.'))
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading">
        <h1>إكمال بيانات الأسرة</h1>
        <p className="muted">
          أكمل البيانات المطلوبة لتفعيل خدمات المستفيد. تُحفظ بيانات الأسرة وأفرادها معًا.
        </p>
      </header>

      {error && <Alert variant="error">{error}</Alert>}

      <form className="stack" onSubmit={handleSubmit}>
        <section className="card card--stack">
          <h2>بيانات الأسرة</h2>
          <div className="form-grid">
            <FormField
              id="headFullName"
              label="اسم رب الأسرة"
              value={headFullName}
              onChange={setHeadFullName}
              maxLength={200}
              required
            />
            <FormField
              id="phone"
              label="رقم الهاتف"
              type="tel"
              value={phone}
              onChange={setPhone}
              maxLength={50}
              required
            />
            <FormField
              id="governorate"
              label="المحافظة"
              value={governorate}
              onChange={setGovernorate}
              maxLength={100}
              required
            />
            <FormField
              id="address"
              label="العنوان"
              value={address}
              onChange={setAddress}
              maxLength={500}
              required
            />
          </div>
        </section>

        <section className="stack" aria-labelledby="members-heading">
          <div className="section-heading">
            <h2 id="members-heading">أفراد الأسرة</h2>
            <Button
              type="button"
              variant="secondary"
              onClick={() => {
                setMembers((current) => [...current, {
                  key: `member-${nextMemberKey}`,
                  data: createEmptyMember(),
                }])
                setNextMemberKey((current) => current + 1)
              }}
            >
              إضافة فرد
            </Button>
          </div>
          {members.map((member, index) => (
            <FamilyMemberFields
              key={member.key}
              idPrefix={`member-${index}`}
              member={member.data}
              onChange={(updated) => updateMember(index, updated)}
              onRemove={members.length > 1
                ? () => setMembers((current) => current.filter((item) => item.key !== member.key))
                : undefined}
            />
          ))}
        </section>

        <Button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'جارٍ حفظ البيانات…' : 'حفظ وإكمال التسجيل'}
        </Button>
      </form>
    </section>
  )
}
