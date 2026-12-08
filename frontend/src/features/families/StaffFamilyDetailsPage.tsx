import { useEffect, useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { Button } from '../../components/Button'
import { FormField } from '../../components/FormField'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { getApiErrorMessage } from '../../services/errors'
import { deactivateFamily, getFamily } from '../../services/familyService'
import { AppRoles } from '../../types/roles'
import { useAuth } from '../auth/authContext'
import type { Family } from './types'

const dateOnly = (value: string) => new Date(value).toLocaleDateString('ar-EG')

export function StaffFamilyDetailsPage() {
  const { familyId = '' } = useParams()
  const { hasRole } = useAuth()
  const isManager = hasRole(AppRoles.Manager)
  const [family, setFamily] = useState<Family | null>(null)
  const [reason, setReason] = useState('')
  const [isLoading, setIsLoading] = useState(true)
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  useEffect(() => {
    let active = true
    getFamily(familyId)
      .then((result) => {
        if (active) setFamily(result)
      })
      .catch((failure: unknown) => {
        if (active) setError(getApiErrorMessage(failure, 'تعذر تحميل بيانات الأسرة.'))
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })
    return () => { active = false }
  }, [familyId])

  const handleDeactivate = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError('')
    setSuccess('')
    setIsSubmitting(true)
    try {
      await deactivateFamily(familyId, reason.trim())
      setSuccess('تم إيقاف حساب الأسرة وتسجيل السبب.')
    } catch (failure: unknown) {
      setError(getApiErrorMessage(failure, 'تعذر إيقاف حساب الأسرة.'))
    } finally {
      setIsSubmitting(false)
    }
  }

  if (isLoading) return <LoadingIndicator label="جارٍ تحميل بيانات الأسرة…" />
  if (!family) return <Alert variant="error">{error || 'لم يتم العثور على الأسرة.'}</Alert>

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading">
        <h1>{isManager ? 'بيانات الأسرة' : 'بيانات الهوية للتحقق'}</h1>
        <p className="muted">تُعرض بيانات الهوية المعتمدة لهذا الدور فقط.</p>
      </header>

      {error && <Alert variant="error">{error}</Alert>}
      {success && <Alert variant="success">{success}</Alert>}

      <section className="card card--stack">
        <h2>معلومات الأسرة</h2>
        <dl className="details">
          <div><dt>اسم رب الأسرة</dt><dd>{family.headFullName}</dd></div>
          <div><dt>العنوان</dt><dd>{family.address}</dd></div>
          <div><dt>رقم الهاتف</dt><dd dir="auto">{family.phone}</dd></div>
          <div><dt>المحافظة</dt><dd>{family.governorate}</dd></div>
          <div><dt>تاريخ التسجيل</dt><dd>{dateOnly(family.createdAt)}</dd></div>
        </dl>
      </section>

      <section className="card card--stack">
        <h2>أفراد الأسرة</h2>
        <div className="card-grid">
          {family.members.map((member) => (
            <article className="card card--stack" key={member.id}>
              <h3>{member.fullName}</h3>
              <dl className="details">
                <div><dt>الرقم القومي</dt><dd dir="ltr">{member.nationalId}</dd></div>
                <div><dt>تاريخ الميلاد</dt><dd>{dateOnly(member.birthDate)}</dd></div>
                <div><dt>النوع</dt><dd>{member.gender}</dd></div>
                <div><dt>صلة القرابة</dt><dd>{member.relation}</dd></div>
                <div><dt>الإعالة</dt><dd>{member.isProvider ? 'مُعيل' : 'غير مُعيل'}</dd></div>
              </dl>
            </article>
          ))}
        </div>
      </section>

      {isManager && !success && (
        <section className="card card--stack">
          <h2>إيقاف حساب الأسرة</h2>
          <p>يتطلب الإيقاف سببًا مسجلًا، وقد يوقف الطلب النشط المرتبط بالأسرة.</p>
          <form className="stack" onSubmit={handleDeactivate}>
            <FormField
              id="deactivationReason"
              label="سبب الإيقاف"
              value={reason}
              onChange={setReason}
              maxLength={500}
              required
            />
            <Button type="submit" variant="secondary" disabled={isSubmitting || !reason.trim()}>
              {isSubmitting ? 'جارٍ الإيقاف…' : 'تأكيد إيقاف الأسرة'}
            </Button>
          </form>
        </section>
      )}

      <Link
        className="button button--ghost"
        to={isManager ? '/manager' : '/reviewer/families'}
      >
        العودة إلى قائمة الأسر
      </Link>
    </section>
  )
}
