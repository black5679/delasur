import { type FormEvent, useEffect, useState } from "react";
import type { AuthForm, AuthMode, StoreSession } from "../types/store";
import { API_URL, readSession } from "../utils/store";

const emptyAuthForm: AuthForm = { firstName: "", lastName: "", email: "", password: "" };

export function useStoreAuth() {
  const [session, setSession] = useState<StoreSession | null>(readSession);
  const [authOpen, setAuthOpen] = useState(false);
  const [authMode, setAuthMode] = useState<AuthMode>("login");
  const [authForm, setAuthForm] = useState<AuthForm>(emptyAuthForm);
  const [authError, setAuthError] = useState("");
  const [authSubmitting, setAuthSubmitting] = useState(false);
  useEffect(() => {
    const parameters = new URLSearchParams(window.location.search);
    const token = parameters.get("reset_token");
    if (token) {
      setAuthForm(current => ({ ...current, password: "" }));
      setAuthMode("reset-password");
      setAuthOpen(true);
    }
  }, []);

  const openAuth = () => {
    setAuthMode("login");
    setAuthForm(emptyAuthForm);
    setAuthError("");
    setAuthOpen(true);
  };

  const submitAuth = async (event: FormEvent) => {
    event.preventDefault();
    setAuthSubmitting(true);
    setAuthError("");
    try {
      if (authMode === "forgot-password") {
        const response = await fetch(`${API_URL}/api/store/auth/forgot-password`, { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ email: authForm.email }) });
        if (!response.ok) throw new Error();
        setAuthError("Si existe una cuenta con ese correo, recibirás un enlace de recuperación.");
        return;
      }
      if (authMode === "reset-password") {
        const token = new URLSearchParams(window.location.search).get("reset_token");
        const response = await fetch(`${API_URL}/api/store/auth/reset-password`, { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ token, password: authForm.password }) });
        if (!response.ok) throw new Error();
        window.history.replaceState({}, "", window.location.pathname);
        setAuthMode("login");
        setAuthForm(emptyAuthForm);
        setAuthError("Contraseña actualizada. Ya puedes iniciar sesión.");
        return;
      }
      if (authMode === "register") {
        const registerResponse = await fetch(`${API_URL}/api/store/auth/register`, {
          method: "POST",
          headers: { "Content-Type": "application/json" },
          body: JSON.stringify(authForm),
        });
        if (!registerResponse.ok) throw new Error("register");
      }

      const loginResponse = await fetch(`${API_URL}/api/store/auth/login`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ email: authForm.email, password: authForm.password }),
      });
      if (!loginResponse.ok) throw new Error("login");
      const data = await loginResponse.json() as { token: string };
      const customerSession = {
        token: data.token,
        email: authForm.email.trim(),
        name: authMode === "register" ? authForm.firstName.trim() : authForm.email.split("@")[0],
      };
      localStorage.setItem("dls-store-session", JSON.stringify(customerSession));
      setSession(customerSession);
      setAuthOpen(false);
      setAuthForm(emptyAuthForm);
    } catch {
      setAuthError(authMode === "login"
        ? "El correo o la contraseña son incorrectos."
        : "No se pudo habilitar la cuenta. Si el correo ya existe, usa su contraseña actual.");
    } finally {
      setAuthSubmitting(false);
    }
  };

  const logout = () => {
    localStorage.removeItem("dls-store-session");
    setSession(null);
    setAuthOpen(false);
  };
  return { session, setSession, authOpen, setAuthOpen, authMode, setAuthMode, authForm, setAuthForm,
    authError, setAuthError, authSubmitting, openAuth, submitAuth, logout };
}
