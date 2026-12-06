import { Link } from 'react-router-dom'

export function AccessDeniedPage() {
  return (
    <section className="page" dir="rtl" lang="ar">
      <div className="card card--centered">
        <h1>غير مسموح بالوصول</h1>
        <p className="muted">لا يملك حسابك الصلاحية اللازمة لعرض هذه الصفحة.</p>
        <Link className="button button--primary" to="/">
          العودة إلى الصفحة الرئيسية
        </Link>
      </div>
    </section>
  )
}
