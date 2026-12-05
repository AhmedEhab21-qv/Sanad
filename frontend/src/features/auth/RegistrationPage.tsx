import { useState, type FormEvent } from 'react'
import { Link, Navigate } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { Button } from '../../components/Button'
import { FormField } from '../../components/FormField'
import { SelectField } from '../../components/SelectField'
import { getApiErrorMessage } from '../../services/errors'
import { register } from '../../services/authService'
import { AppRoles } from '../../types/roles'
import { useAuth } from './authContext'

type AccountType = typeof AppRoles.Beneficiary | typeof AppRoles.Donor

interface FieldErrors {
  email?: string
  password?: string
}

const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

export function RegistrationPage() {
  const { isAuthenticated } = useAuth()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [accountType, setAccountType] = useState<AccountType>(AppRoles.Beneficiary)
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({})
  const [submitError, setSubmitError] = useState('')
  const [requiresFamilyOnboarding, setRequiresFamilyOnboarding] = useState(false)
  const [registrationComplete, setRegistrationComplete] = useState(false)
  const [isSubmitting, setIsSubmitting] = useState(false)

  if (isAuthenticated) return <Navigate to="/" replace />

  const validate = (): FieldErrors => {
    const errors: FieldErrors = {}
    if (!email.trim()) {
      errors.email = 'البريد الإلكتروني مطلوب.'
    } else if (!emailPattern.test(email.trim())) {
      errors.email = 'أدخل بريدًا إلكترونيًا صحيحًا.'
    }
    if (password.length < 8 || !/[A-Z]/.test(password) || !/\d/.test(password)) {
      errors.password = 'يجب أن تتكون كلمة المرور من ٨ أحرف على الأقل، وتتضمن حرفًا كبيرًا ورقمًا.'
    }
    return errors
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setSubmitError('')

    const errors = validate()
    setFieldErrors(errors)
    if (Object.keys(errors).length > 0) {
      return
    }

    setIsSubmitting(true)
    try {
      const response = await register(email.trim(), password, accountType)
      setRequiresFamilyOnboarding(response.requiresFamilyOnboarding)
      setRegistrationComplete(true)
    } catch (error: unknown) {
      setSubmitError(getApiErrorMessage(error, 'تعذر إنشاء الحساب. تحقق من البيانات وحاول مرة أخرى.'))
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <div className="login-page" dir="rtl" lang="ar">
      <section className="login-card" aria-labelledby="register-heading">
        <div className="login-brand">
          <span className="brand-mark">S</span>
          <span>SANAD</span>
        </div>
        <h1 id="register-heading">إنشاء حساب</h1>
        <p className="muted">اختر نوع الحساب المناسب. لا يمكن تغيير نوع الحساب ذاتيًا لاحقًا.</p>

        {registrationComplete ? (
          <div className="stack">
            <Alert variant="success">
              {requiresFamilyOnboarding
                ? 'تم إنشاء حساب المستفيد. سجّل الدخول لإكمال بيانات الأسرة قبل استخدام خدمات المستفيد.'
                : 'تم إنشاء حساب المتبرع. يمكنك تسجيل الدخول للمتابعة.'}
            </Alert>
            <Link className="button button--primary button--full" to="/login">
              الانتقال إلى تسجيل الدخول
            </Link>
          </div>
        ) : (
          <>
            {submitError && <Alert variant="error">{submitError}</Alert>}
            <form onSubmit={handleSubmit} noValidate>
              <SelectField
                id="accountType"
                label="نوع الحساب"
                value={accountType}
                onChange={(value) => {
                  if (value === AppRoles.Beneficiary || value === AppRoles.Donor) {
                    setAccountType(value)
                  }
                }}
                options={[
                  { value: AppRoles.Beneficiary, label: 'مستفيد' },
                  { value: AppRoles.Donor, label: 'متبرع' },
                ]}
                placeholder="اختر نوع الحساب"
                required
              />
              <FormField
                id="email"
                label="البريد الإلكتروني"
                type="email"
                value={email}
                onChange={setEmail}
                error={fieldErrors.email}
                autoComplete="email"
                required
              />
              <FormField
                id="password"
                label="كلمة المرور"
                type="password"
                value={password}
                onChange={setPassword}
                error={fieldErrors.password}
                autoComplete="new-password"
                required
              />
              <Button type="submit" fullWidth disabled={isSubmitting}>
                {isSubmitting ? 'جارٍ إنشاء الحساب…' : 'إنشاء الحساب'}
              </Button>
            </form>
          </>
        )}

        <p className="auth-switch">
          لديك حساب؟ <Link to="/login">تسجيل الدخول</Link>
        </p>
      </section>
    </div>
  )
}
