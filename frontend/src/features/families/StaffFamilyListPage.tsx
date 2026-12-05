import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Alert } from '../../components/Alert'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { getApiErrorMessage } from '../../services/errors'
import { getFamilySummaries } from '../../services/familyService'
import { AppRoles } from '../../types/roles'
import { useAuth } from '../auth/authContext'
import type { FamilySummary } from './types'

const pageSize = 20

export function StaffFamilyListPage() {
  const { hasRole } = useAuth()
  const isManager = hasRole(AppRoles.Manager)
  const [families, setFamilies] = useState<FamilySummary[]>([])
  const [page, setPage] = useState(1)
  const [hasMore, setHasMore] = useState(false)
  const [isLoading, setIsLoading] = useState(true)
  const [isLoadingMore, setIsLoadingMore] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    let active = true
    getFamilySummaries(1, pageSize)
      .then((result) => {
        if (active) {
          setFamilies(result)
          setHasMore(result.length === pageSize)
        }
      })
      .catch((reason: unknown) => {
        if (active) setError(getApiErrorMessage(reason, 'تعذر تحميل قائمة الأسر.'))
      })
      .finally(() => {
        if (active) setIsLoading(false)
      })
    return () => { active = false }
  }, [])

  const loadMore = async () => {
    const nextPage = page + 1
    setError('')
    setIsLoadingMore(true)
    try {
      const nextFamilies = await getFamilySummaries(nextPage, pageSize)
      setFamilies((current) => [...current, ...nextFamilies])
      setPage(nextPage)
      setHasMore(nextFamilies.length === pageSize)
    } catch (reason: unknown) {
      setError(getApiErrorMessage(reason, 'تعذر تحميل المزيد من الأسر.'))
    } finally {
      setIsLoadingMore(false)
    }
  }

  if (isLoading) return <LoadingIndicator label="جارٍ تحميل قائمة الأسر…" />

  return (
    <section className="page" dir="rtl" lang="ar">
      <header className="page-heading">
        <h1>{isManager ? 'إدارة الأسر' : 'الأسر المرتبطة بمهام التحقق'}</h1>
        <p className="muted">
          تعرض القائمة ملخصات الأسر فقط. تظهر بيانات الهوية في صفحة التفاصيل ضمن الصلاحيات المعتمدة.
        </p>
      </header>

      {error && <Alert variant="error">{error}</Alert>}
      {families.length === 0 && !error ? (
        <div className="card card--centered">
          <h2>لا توجد أسر لعرضها</h2>
        </div>
      ) : (
        <div className="card-grid">
          {families.map((family) => (
            <article className="card card--stack" key={family.id}>
              <h2>أسرة مسجلة</h2>
              <dl className="details">
                <div><dt>المحافظة</dt><dd>{family.governorate}</dd></div>
                <div><dt>عدد الأفراد</dt><dd>{family.memberCount}</dd></div>
                <div><dt>تاريخ التسجيل</dt><dd>{new Date(family.createdAt).toLocaleDateString('ar-EG')}</dd></div>
                <div><dt>الحالة</dt><dd>{family.isActive ? 'نشطة' : 'غير نشطة'}</dd></div>
              </dl>
              <Link
                className="button button--secondary"
                to={isManager ? `/manager/families/${family.id}` : `/reviewer/families/${family.id}`}
              >
                عرض التفاصيل
              </Link>
            </article>
          ))}
        </div>
      )}
      {hasMore && (
        <button
          type="button"
          className="button button--ghost"
          onClick={() => void loadMore()}
          disabled={isLoadingMore}
        >
          {isLoadingMore ? 'جارٍ التحميل…' : 'تحميل المزيد'}
        </button>
      )}
    </section>
  )
}
