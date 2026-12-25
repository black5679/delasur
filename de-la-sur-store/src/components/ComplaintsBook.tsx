import { type FormEvent, useEffect, useState } from "react";
import { API_URL } from "../utils/store";

const provider = {
  name: import.meta.env.VITE_PROVIDER_LEGAL_NAME ?? "De La Sur",
  ruc: import.meta.env.VITE_PROVIDER_RUC ?? "RUC pendiente de configuración",
  address: import.meta.env.VITE_PROVIDER_ADDRESS ?? "Domicilio pendiente de configuración",
  bookCode: import.meta.env.VITE_COMPLAINTS_BOOK_CODE ?? "WEB-01",
};

type Props = { open: boolean; onClose: () => void };
type ReferenceOption = { code: string; name: string };
const initial = { consumerName: "", documentType: "DNI", documentNumber: "", address: "", phone: "", email: "", isMinor: false,
  representativeName: "", representativeAddress: "", representativePhone: "", representativeEmail: "", goodType: "Product", goodDescription: "",
  claimedAmount: "", type: "Claim", detail: "", request: "" };

export default function ComplaintsBook({ open, onClose }: Props) {
  const [form, setForm] = useState(initial); const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState(""); const [code, setCode] = useState("");
  const [documentTypes, setDocumentTypes] = useState<ReferenceOption[]>([]);
  useEffect(() => {
    if (!open || documentTypes.length > 0) return;
    void fetch(`${API_URL}/api/ReferenceData`).then(response => {
      if (!response.ok) throw new Error();
      return response.json() as Promise<{ identityDocumentTypes: ReferenceOption[] }>;
    }).then(data => setDocumentTypes(data.identityDocumentTypes)).catch(() => setError("No se pudieron cargar los tipos de documento."));
  }, [documentTypes.length, open]);
  const set = (key: keyof typeof initial, value: string | boolean) => setForm(current => ({ ...current, [key]: value }));
  const submit = async (event: FormEvent) => { event.preventDefault(); setSubmitting(true); setError(""); try {
    const response = await fetch(`${API_URL}/api/Complaints`, { method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ ...form, claimedAmount: form.claimedAmount ? Number(form.claimedAmount) : null,
      representativeName: form.isMinor ? form.representativeName : null, representativeAddress: form.isMinor ? form.representativeAddress : null, representativePhone: form.isMinor ? form.representativePhone : null, representativeEmail: form.isMinor ? form.representativeEmail : null }) });
    if (!response.ok) { const p = await response.json().catch(() => null) as { detail?: string; title?: string } | null; throw new Error(p?.detail ?? p?.title ?? "No se pudo registrar la hoja."); }
    setCode(((await response.json()) as { code: string }).code); setForm(initial);
  } catch (e) { setError(e instanceof Error ? e.message : "No se pudo registrar la hoja."); } finally { setSubmitting(false); } };
  if (!open) return null;
  const input = (key: keyof typeof initial, options: Record<string, unknown> = {}) => <input {...options} value={String(form[key])} onChange={e => set(key, e.target.value)} />;
  return <div className="complaint-overlay"><section className="complaint-dialog" role="dialog" aria-modal="true" aria-labelledby="complaint-title"><button className="auth-close" onClick={onClose} aria-label="Cerrar">×</button>
    {code ? <div className="complaint-success"><p className="eyebrow">Hoja registrada</p><h2 id="complaint-title">Recibimos tu solicitud</h2><p>Tu código de seguimiento es:</p><strong>{code}</strong><p>Enviaremos la constancia al correo registrado. Conserva el código y tu documento.</p><button className="auth-primary" onClick={onClose}>Cerrar</button></div> : <><p className="eyebrow">Libro de Reclamaciones</p><h2 id="complaint-title">Hoja de Reclamación</h2><div className="provider-data"><strong>{provider.name}<br />{provider.ruc}</strong><span>{provider.address}<br />Código del libro: {provider.bookCode}</span></div>
    <form className="complaint-form" onSubmit={submit}><h3>1. Identificación del consumidor</h3><div className="complaint-grid"><label className="wide">Nombre completo{input("consumerName", { required: true, maxLength: 200 })}</label><label>Tipo de documento<select value={form.documentType} onChange={e => set("documentType", e.target.value)}>{documentTypes.map(option => <option key={option.code} value={option.code}>{option.name}</option>)}</select></label><label>Número de documento{input("documentNumber", { required: true, maxLength: 20 })}</label><label className="wide">Domicilio{input("address", { required: true, maxLength: 300 })}</label><label>Teléfono{input("phone", { required: true, maxLength: 30 })}</label><label>Correo electrónico{input("email", { required: true, type: "email", maxLength: 254 })}</label></div>
    <label className="minor-check"><input type="checkbox" checked={form.isMinor} onChange={e => set("isMinor", e.target.checked)} /> El consumidor es menor de edad</label>{form.isMinor && <div className="complaint-grid minor-fields"><label className="wide">Padre, madre o representante{input("representativeName", { required: true })}</label><label className="wide">Domicilio del representante{input("representativeAddress", { required: true })}</label><label>Teléfono{input("representativePhone", { required: true })}</label><label>Correo{input("representativeEmail", { required: true, type: "email" })}</label></div>}
    <h3>2. Identificación del bien contratado</h3><div className="choice-row"><label><input type="radio" checked={form.goodType === "Product"} onChange={() => set("goodType", "Product")} /> Producto</label><label><input type="radio" checked={form.goodType === "Service"} onChange={() => set("goodType", "Service")} /> Servicio</label></div><div className="complaint-grid"><label className="wide">Descripción{input("goodDescription", { required: true, maxLength: 500 })}</label><label>Monto reclamado (S/){input("claimedAmount", { type: "number", min: 0, step: "0.01" })}</label></div>
    <h3>3. Detalle y pedido</h3><div className="choice-row"><label><input type="radio" checked={form.type === "Claim"} onChange={() => set("type", "Claim")} /> Reclamo</label><label><input type="radio" checked={form.type === "Complaint"} onChange={() => set("type", "Complaint")} /> Queja</label></div><small className="definitions">Reclamo: disconformidad con un producto o servicio. Queja: malestar respecto a la atención al público.</small><label>Detalle<textarea required minLength={10} maxLength={2000} rows={5} value={form.detail} onChange={e => set("detail", e.target.value)} /></label><label>Pedido concreto<textarea required maxLength={1000} rows={3} value={form.request} onChange={e => set("request", e.target.value)} /></label><p className="legal-note">La presentación de esta hoja no impide acudir a otras vías ni es requisito previo para denunciar ante INDECOPI. El proveedor debe responder en un plazo máximo de 15 días hábiles improrrogables.</p>{error && <div className="auth-error" role="alert">{error}</div>}<button className="auth-primary" disabled={submitting}>{submitting ? "Registrando…" : "Registrar hoja"}</button></form></>}
  </section></div>;
}
