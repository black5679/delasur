import type { FormEvent } from "react";
import type { AuthForm, AuthMode, StoreSession } from "../types/store";

type Props = {
  open: boolean;
  session: StoreSession | null;
  mode: AuthMode;
  form: AuthForm;
  error: string;
  submitting: boolean;
  onClose: () => void;
  onSubmit: (event: FormEvent) => void;
  onFormChange: (form: AuthForm) => void;
  onToggleMode: () => void;
  onForgotPassword: () => void;
  onLogout: () => void;
};

export default function AuthModal({ open, session, mode, form, error, submitting, onClose, onSubmit, onFormChange, onToggleMode, onForgotPassword, onLogout }: Props) {
  if (!open) return null;
  return <div className="auth-overlay" onMouseDown={() => !submitting && onClose()}>
    <section className="auth-dialog" role="dialog" aria-modal="true" aria-labelledby="auth-title" onMouseDown={event => event.stopPropagation()}>
      <button className="auth-close" type="button" onClick={onClose} aria-label="Cerrar">×</button>
      {session ? <div className="account-summary">
        <p className="eyebrow">Mi cuenta</p>
        <h2 id="auth-title">Hola, {session.name}</h2>
        <p>{session.email}</p>
        <button className="auth-primary" type="button" onClick={onLogout}>Cerrar sesión</button>
      </div> : <>
        <p className="eyebrow">De La Sur</p>
        <h2 id="auth-title">{mode === "login" ? "Bienvenida de nuevo" : mode === "register" ? "Crea tu cuenta" : mode === "forgot-password" ? "Recupera tu contraseña" : "Nueva contraseña"}</h2>
        <p className="auth-intro">{mode === "login" ? "Ingresa para continuar con tu compra." : mode === "register" ? "Crea tu cuenta para continuar." : mode === "forgot-password" ? "Te enviaremos un enlace seguro a tu correo." : "Elige una contraseña nueva para tu cuenta."}</p>
        <form className="auth-form" onSubmit={onSubmit}>
          {mode === "register" && <div className="auth-name-row">
            <label>Nombres<input required maxLength={100} autoComplete="given-name" value={form.firstName} onChange={event => onFormChange({ ...form, firstName: event.target.value })} /></label>
            <label>Apellidos<input required maxLength={100} autoComplete="family-name" value={form.lastName} onChange={event => onFormChange({ ...form, lastName: event.target.value })} /></label>
          </div>}
          {mode !== "reset-password" && <label>Correo electrónico<input required type="email" maxLength={200} autoComplete="email" value={form.email} onChange={event => onFormChange({ ...form, email: event.target.value })} /></label>}
          {mode !== "forgot-password" && <label>Contraseña<input required type="password" minLength={8} maxLength={100} autoComplete={mode === "login" ? "current-password" : "new-password"} value={form.password} onChange={event => onFormChange({ ...form, password: event.target.value })} /></label>}
          {error && <div className="auth-error" role="alert">{error}</div>}
          <button className="auth-primary" disabled={submitting}>{submitting ? "Procesando..." : mode === "login" ? "Iniciar sesión" : mode === "register" ? "Crear cuenta" : mode === "forgot-password" ? "Enviar enlace" : "Cambiar contraseña"}</button>
        </form>
        {mode === "login" && <><button className="auth-switch" type="button" onClick={onToggleMode}>¿No tienes cuenta? Regístrate</button><button className="auth-switch" type="button" onClick={onForgotPassword}>¿Olvidaste tu contraseña?</button></>}
        {mode !== "login" && <button className="auth-switch" type="button" onClick={onToggleMode}>Volver a iniciar sesión</button>}
      </>}
    </section>
  </div>;
}
