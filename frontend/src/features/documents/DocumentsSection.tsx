import { useCallback, useEffect, useState } from 'react'
import type { ChangeEvent, FormEvent } from 'react'
import { Alert } from '../../components/Alert'
import { Button } from '../../components/Button'
import { LoadingIndicator } from '../../components/LoadingIndicator'
import { SelectField } from '../../components/SelectField'
import {
  listDocuments,
  openDocumentFile,
  rejectDocument,
  uploadDocument,
  verifyDocument,
} from '../../services/documentService'
import { getApiErrorMessage } from '../../services/errors'
import { documentTypes } from '../../types/documents'
import type { CaseDocument } from '../../types/documents'

const MAX_BYTES = 5 * 1024 * 1024
const allowedExtensions = ['.pdf', '.jpg', '.jpeg', '.png']

const typeLabels: Record<string, string> = {
  ID: 'بطاقة الهوية',
  BirthCert: 'شهادة الميلاد',
  Income: 'إثبات الدخل',
  Medical: 'تقرير طبي',
  Housing: 'إثبات السكن',
}

const statusLabels: Record<string, string> = {
  Draft: 'بانتظار المراجعة',
  PendingReview: 'قيد المراجعة',
  Verified: 'تم التحقق',
  Rejected: 'مرفوض',
}

interface DocumentsSectionProps {
  caseId: string
  mode: 'beneficiary' | 'reviewer'
  caseStatus: string
}

export function DocumentsSection({ caseId, mode, caseStatus }: DocumentsSectionProps) {
  const [documents, setDocuments] = useState<CaseDocument[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [loadError, setLoadError] = useState('')
  const [actionError, setActionError] = useState('')
  const [successMessage, setSuccessMessage] = useState('')
  const [isBusy, setIsBusy] = useState(false)

  const [type, setType] = useState('ID')
  const [file, setFile] = useState<File | null>(null)
  const [fileInputKey, setFileInputKey] = useState(0)

  const [rejectingId, setRejectingId] = useState('')
  const [rejectReason, setRejectReason] = useState('')

  const canUpload = mode === 'beneficiary' && caseStatus === 'Draft'
  const canReview = mode === 'reviewer' && caseStatus === 'PendingReview'

  const load = useCallback(async () => {
    try {
      setDocuments(await listDocuments(caseId))
      setLoadError('')
    } catch (reason: unknown) {
      setLoadError(getApiErrorMessage(reason, 'تعذر تحميل المستندات.'))
    } finally {
      setIsLoading(false)
    }
  }, [caseId])

  useEffect(() => {
    void load()
  }, [load])

  function handleFileChange(event: ChangeEvent<HTMLInputElement>) {
    setFile(event.target.files?.[0] ?? null)
  }

  async function handleUpload(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setActionError('')
    setSuccessMessage('')

    if (!file) {
      setActionError('اختر ملفاً أولاً.')
      return
    }
    const lowerName = file.name.toLowerCase()
    if (!allowedExtensions.some((extension) => lowerName.endsWith(extension))) {
      setActionError('يُسمح فقط بملفات PDF أو JPG أو PNG.')
      return
    }
    if (file.size > MAX_BYTES) {
      setActionError('حجم الملف يجب ألا يتجاوز 5 ميجابايت.')
      return
    }

    setIsBusy(true)
    try {
      await uploadDocument(caseId, type, file)
      setSuccessMessage('تم رفع المستند.')
      setFile(null)
      setFileInputKey((current) => current + 1)
      await load()
    } catch (reason: unknown) {
      setActionError(getApiErrorMessage(reason, 'تعذر رفع المستند.'))
    } finally {
      setIsBusy(false)
    }
  }

  async function handleOpen(id: string) {
    setActionError('')
    try {
      await openDocumentFile(id)
    } catch (reason: unknown) {
      setActionError(getApiErrorMessage(reason, 'تعذر فتح الملف.'))
    }
  }

  async function handleVerify(id: string) {
    setActionError('')
    setSuccessMessage('')
    setIsBusy(true)
    try {
      await verifyDocument(id)
      setSuccessMessage('تم اعتماد المستند.')
      await load()
    } catch (reason: unknown) {
      setActionError(getApiErrorMessage(reason, 'تعذر اعتماد المستند.'))
    } finally {
      setIsBusy(false)
    }
  }

  async function handleReject(id: string) {
    setActionError('')
    setSuccessMessage('')
    if (!rejectReason.trim()) {
      setActionError('سبب الرفض مطلوب.')
      return
    }
    setIsBusy(true)
    try {
      await rejectDocument(id, rejectReason.trim())
      setSuccessMessage('تم رفض المستند.')
      setRejectingId('')
      setRejectReason('')
      await load()
    } catch (reason: unknown) {
      setActionError(getApiErrorMessage(reason, 'تعذر رفض المستند.'))
    } finally {
      setIsBusy(false)
    }
  }

  return (
    <section className="card card--stack" aria-labelledby="documents-heading">
      <h2 id="documents-heading">المستندات</h2>

      {actionError && <Alert variant="error">{actionError}</Alert>}
      {successMessage && <Alert variant="success">{successMessage}</Alert>}

      {canUpload && (
        <form className="stack" onSubmit={handleUpload} noValidate>
          <SelectField
            id="documentType"
            label="نوع المستند"
            value={type}
            onChange={setType}
            placeholder="اختر النوع"
            options={documentTypes.map((value) => ({ value, label: typeLabels[value] }))}
            required
          />
          <div className="form-field">
            <label htmlFor="documentFile">الملف</label>
            <input
              key={fileInputKey}
              id="documentFile"
              type="file"
              accept=".pdf,.jpg,.jpeg,.png"
              onChange={handleFileChange}
            />
            <span className="form-hint">PDF أو JPG أو PNG، بحد أقصى 5 ميجابايت.</span>
          </div>
          <Button type="submit" disabled={isBusy}>
            {isBusy ? 'جارٍ الرفع…' : 'رفع المستند'}
          </Button>
        </form>
      )}
      {mode === 'beneficiary' && !canUpload && (
        <Alert variant="info">يمكن رفع المستندات فقط أثناء حالة المسودة.</Alert>
      )}

      {isLoading ? (
        <LoadingIndicator label="جارٍ تحميل المستندات…" />
      ) : loadError ? (
        <Alert variant="error">{loadError}</Alert>
      ) : documents.length === 0 ? (
        <Alert variant="info">لا توجد مستندات مرفوعة بعد.</Alert>
      ) : (
        <ul className="item-list">
          {documents.map((item) => {
            const isReviewable = canReview && (item.status === 'Draft' || item.status === 'PendingReview')
            return (
              <li className="item-list__item" key={item.id}>
                <div className="item-list__meta">
                  <strong>{typeLabels[item.type] ?? item.type}</strong>
                  <span className="chip">{statusLabels[item.status] ?? item.status}</span>
                  <time dateTime={item.uploadedAt}>{new Date(item.uploadedAt).toLocaleString('ar-EG')}</time>
                </div>
                {item.rejectionReason && <p>{item.rejectionReason}</p>}
                <div className="row">
                  <Button variant="secondary" size="sm" onClick={() => void handleOpen(item.id)}>
                    فتح الملف
                  </Button>
                  {isReviewable && rejectingId !== item.id && (
                    <>
                      <Button size="sm" disabled={isBusy} onClick={() => void handleVerify(item.id)}>
                        اعتماد
                      </Button>
                      <Button variant="ghost" size="sm" onClick={() => { setRejectingId(item.id); setRejectReason('') }}>
                        رفض
                      </Button>
                    </>
                  )}
                </div>
                {isReviewable && rejectingId === item.id && (
                  <div className="stack">
                    <div className="form-field">
                      <label htmlFor={`reject-${item.id}`}>سبب الرفض</label>
                      <textarea
                        id={`reject-${item.id}`}
                        value={rejectReason}
                        maxLength={1000}
                        onChange={(event) => setRejectReason(event.target.value)}
                      />
                    </div>
                    <div className="row">
                      <Button variant="ghost" size="sm" onClick={() => setRejectingId('')}>إلغاء</Button>
                      <Button size="sm" disabled={isBusy} onClick={() => void handleReject(item.id)}>
                        تأكيد الرفض
                      </Button>
                    </div>
                  </div>
                )}
              </li>
            )
          })}
        </ul>
      )}
    </section>
  )
}