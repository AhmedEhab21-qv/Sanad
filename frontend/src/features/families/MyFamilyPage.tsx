import { useEffect, useState, type FormEvent } from 'react'
import { Alert } from '../../components/Alert'
import { Button } from '../../components/Button'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { getApiErrorMessage } from '../../services/errors'
import { addFamilyMember, getMyFamily } from '../../services/familyService'
import { FamilyMemberFields } from './components/FamilyMemberFields'
import type { Family, FamilyMemberRequest } from './types'

const emptyMember: FamilyMemberRequest = {
  fullName: '',
  nationalId: '',
  birthDate: '',
  gender: '',
  relation: '',
  isProvider: false,
}

const formatDate = (value: string) => new Date(value).toLocaleDateString('ar-EG')

export function MyFamilyPage() {
  const [family, setFamily] = useState<Family | null>(null)
  const [member, setMember] = useState(emptyMember)
  const [isLoading, setIsLoading] = useState(true)
  const [isAddingMember, setIsAddingMember] = useState(false)
  const [error, setError] = useState('')
  const [memberError, setMemberError] = useState('')
  const [success, setSuccess] = useState('')

  useEffect(() => {
    let active = true
    getMyFamily()
      .then((result) => {
        if (active) setFamily(result)
      })
      .catch((reason: unknown) => {
        if (active) setError(getApiErrorMessage(reason, 'تعذر تحميل بيانات الأسرة.'))
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })
    return () => { active = false }
  }, [])

  const handleAddMember = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setMemberError('')
    setSuccess('')
    setIsAddingMember(true)
    try {
      const created = await addFamilyMember(member)
      setFamily((current) => current ? { ...current, members: [...current.members, created] } : current)
      setMember(emptyMember)
      setSuccess('تمت إضافة فرد الأسرة بنجاح.')
    } catch (reason: unknown) {
      setMemberError(getApiErrorMessage(reason, 'تعذرت إضافة فرد الأسرة. راجع البيانات وحاول مرة أخرى.'))
    } finally {
      setIsAddingMember(false)
    }
  }

  if (isLoading) return <LoadingIndicator label="جارٍ تحميل بيانات الأسرة…" />
  if (error) return <Alert variant="error">{error}</Alert>
  if (!family) return <Alert variant="error">لم يتم العثور على بيانات الأسرة.</Alert>

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading">
        <h1>أسرتي</h1>
        <p className="muted">بيانات الأسرة وأفرادها المسجلون.</p>
      </header>

      <section className="card card--stack" aria-labelledby="family-heading">
        <h2 id="family-heading">بيانات الأسرة</h2>
        <dl className="details">
          <div><dt>اسم رب الأسرة</dt><dd>{family.headFullName}</dd></div>
          <div><dt>العنوان</dt><dd>{family.address}</dd></div>
          <div><dt>رقم الهاتف</dt><dd dir="auto">{family.phone}</dd></div>
          <div><dt>المحافظة</dt><dd>{family.governorate}</dd></div>
          <div><dt>تاريخ التسجيل</dt><dd>{formatDate(family.createdAt)}</dd></div>
        </dl>
      </section>

      <section className="card card--stack" aria-labelledby="members-heading">
        <h2 id="members-heading">أفراد الأسرة ({family.members.length})</h2>
        {family.members.length === 0 ? (
          <p className="muted">لا يوجد أفراد مسجلون في الأسرة.</p>
        ) : (
          <div className="card-grid">
            {family.members.map((item) => (
              <article className="card card--stack" key={item.id}>
                <h3>{item.fullName}</h3>
                <dl className="details">
                  <div><dt>الرقم القومي</dt><dd dir="ltr">{item.nationalId}</dd></div>
                  <div><dt>تاريخ الميلاد</dt><dd>{formatDate(item.birthDate)}</dd></div>
                  <div><dt>النوع</dt><dd>{item.gender}</dd></div>
                  <div><dt>صلة القرابة</dt><dd>{item.relation}</dd></div>
                  <div><dt>الإعالة</dt><dd>{item.isProvider ? 'مُعيل' : 'غير مُعيل'}</dd></div>
                </dl>
              </article>
            ))}
          </div>
        )}
      </section>

      <section className="card card--stack" aria-labelledby="add-member-heading">
        <h2 id="add-member-heading">إضافة فرد للأسرة</h2>
        {memberError && <Alert variant="error">{memberError}</Alert>}
        {success && <Alert variant="success">{success}</Alert>}
        <form className="stack" onSubmit={handleAddMember}>
          <FamilyMemberFields
            idPrefix="new-member"
            member={member}
            onChange={setMember}
          />
          <Button type="submit" disabled={isAddingMember}>
            {isAddingMember ? 'جارٍ الإضافة…' : 'إضافة الفرد'}
          </Button>
        </form>
      </section>
    </section>
  )
}
