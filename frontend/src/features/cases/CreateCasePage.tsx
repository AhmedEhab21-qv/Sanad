import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { CaseSurveyForm } from './components/CaseSurveyForm'
import { createCase } from '../../services/caseService'
import type { CaseSurvey } from './types'

export function CreateCasePage() {
  const navigate = useNavigate()
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleCreate = async (survey: CaseSurvey) => {
    setIsSubmitting(true)
    try {
      const created = await createCase({ survey })
      navigate(`/beneficiary/cases/${created.id}`, { replace: true })
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading">
        <h1>إنشاء طلب مساعدة</h1>
        <p className="muted">أكمل بيانات الأسرة والتقييم لإعداد الطلب كمسودة.</p>
      </header>
      <CaseSurveyForm
        submitLabel="حفظ الطلب كمسودة"
        isSubmitting={isSubmitting}
        onSubmit={handleCreate}
      />
    </section>
  )
}
