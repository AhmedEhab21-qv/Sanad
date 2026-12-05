interface FormFieldProps {
  id: string
  label: string
  value: string
  onChange: (value: string) => void
  error?: string
  hint?: string
  type?: 'text' | 'email' | 'password' | 'tel' | 'date' | 'number'
  inputMode?: 'email' | 'numeric' | 'decimal' | 'tel' | 'text'
  autoComplete?: string
  min?: number | string
  max?: number | string
  step?: number
  maxLength?: number
  pattern?: string
  required?: boolean
}

export function FormField({
  id,
  label,
  value,
  onChange,
  error,
  hint,
  type = 'text',
  inputMode,
  autoComplete,
  min,
  max,
  step,
  maxLength,
  pattern,
  required = false,
}: FormFieldProps) {
  const describedBy = [
    hint ? `${id}-hint` : '',
    error ? `${id}-error` : '',
  ].filter(Boolean).join(' ') || undefined

  return (
    <div className="form-field">
      <label htmlFor={id}>{label}</label>
      <input
        id={id}
        name={id}
        type={type}
        inputMode={inputMode}
        value={value}
        onChange={(event) => onChange(event.target.value)}
        dir={type === 'email' || type === 'password' || type === 'number' || type === 'date' ? 'ltr' : 'auto'}
        autoComplete={autoComplete}
        min={min}
        max={max}
        step={step}
        maxLength={maxLength}
        pattern={pattern}
        aria-invalid={Boolean(error)}
        aria-describedby={describedBy}
        required={required}
      />
      {hint && <span className="form-hint" id={`${id}-hint`}>{hint}</span>}
      {error && (
        <span className="field-error" id={`${id}-error`}>
          {error}
        </span>
      )}
    </div>
  )
}
