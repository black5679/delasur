import { type FormEvent, useCallback, useEffect, useState } from "react";
import { Badge, Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Row, Table } from "react-bootstrap";
import { LuFilePlus2, LuReceiptText } from "react-icons/lu";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import { billingApi } from "@/helpers/api/commercial.api";
import type { ElectronicInvoice, ElectronicInvoiceInput, InvoiceStatus } from "@/types/commercial";
import TablePagination from "@/components/table/TablePagination";
import { FormSelect } from "@/components/wrappers/Select";

const emptyForm: ElectronicInvoiceInput = { type: "Receipt", series: "B001", number: 1, customerDocumentNumber: "", customerName: "", total: 0, taxTotal: 0 };
const statusInfo: Record<InvoiceStatus, [string, string]> = { Pending: ["Pendiente", "warning"], Processing: ["Procesando", "info"], Accepted: ["Aceptado", "success"], Rejected: ["Rechazado", "danger"] };
const statusOptions: { id: number; status: InvoiceStatus }[] = [
  { id: 1, status: "Pending" },
  { id: 2, status: "Processing" },
  { id: 3, status: "Accepted" },
  { id: 4, status: "Rejected" },
];
const money = new Intl.NumberFormat("es-PE", { style: "currency", currency: "PEN" });

const Billing = () => {
  const [invoices, setInvoices] = useState<ElectronicInvoice[]>([]);
  const [form, setForm] = useState<ElectronicInvoiceInput>(emptyForm);
  const [show, setShow] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");
  const [dateFilter, setDateFilter] = useState("");
  const [page, setPage] = useState(1), [pageSize, setPageSize] = useState(10), [totalItems, setTotalItems] = useState(0), [totalPages, setTotalPages] = useState(1);
  const load = useCallback(async () => { try { const result = (await billingApi.get({ page, pageSize, search: search || undefined, date: dateFilter || undefined, statusId: statusFilter === "all" ? undefined : Number(statusFilter) })).data; setInvoices(result.items); setTotalItems(result.totalItems); setTotalPages(result.totalPages); } catch { setError("No se pudieron cargar los comprobantes electrónicos."); } }, [page, pageSize, search, dateFilter, statusFilter]);
  useEffect(() => { void load(); }, [load]);
  const save = async (event: FormEvent) => { event.preventDefault(); setSaving(true); setError(""); try { await billingApi.issue(form); setShow(false); setForm(emptyForm); await load(); } catch { setError("No se pudo emitir el comprobante. Revisa los datos y la configuración de Nubefact."); } finally { setSaving(false); } };

  return <Container fluid><PageBreadcrumb title="Facturación electrónica" />
    {error ? <div className="alert alert-danger" role="alert">{error}</div> : null}
    <Card><CardHeader className="d-flex justify-content-between align-items-center"><div><h4 className="mb-1"><LuReceiptText className="me-2" />Comprobantes electrónicos</h4><span className="text-muted">Consulta el estado comunicado por el proveedor electrónico.</span></div><Button onClick={() => { setForm(emptyForm); setShow(true); }}><LuFilePlus2 className="me-1" />Emitir comprobante</Button></CardHeader>
      <CardHeader className="border-top"><Row className="g-2"><Col lg={5}><Form.Control type="search" placeholder="Buscar por cliente, documento o comprobante" value={search} onChange={event => { setSearch(event.target.value); setPage(1); }} /></Col><Col lg={3}><Form.Control type="date" aria-label="Filtrar por fecha" value={dateFilter} onChange={event => { setDateFilter(event.target.value); setPage(1); }} /></Col><Col lg={3}><FormSelect aria-label="Filtrar por estado" value={statusFilter} onChange={event => { setStatusFilter(event.target.value); setPage(1); }}><option value="all">Todos los estados</option>{statusOptions.map(option => <option key={option.id} value={option.id}>{statusInfo[option.status][0]}</option>)}</FormSelect></Col><Col lg={1}><FormSelect aria-label="Registros por página" value={pageSize} onChange={event => { setPageSize(Number(event.target.value)); setPage(1); }}><option>10</option><option>25</option><option>50</option></FormSelect></Col></Row></CardHeader>
      <Table responsive hover className="mb-0 align-middle"><thead><tr><th>Comprobante</th><th>Fecha</th><th>Cliente</th><th>Documento</th><th className="text-end">Total</th><th>Estado</th><th>Referencia</th></tr></thead><tbody>{invoices.map(invoice => <tr key={invoice.id}><td className="fw-semibold">{invoice.series}-{invoice.number.toString().padStart(8, "0")}</td><td>{new Date(invoice.createdAt).toLocaleString("es-PE")}</td><td>{invoice.customerName}</td><td>{invoice.customerDocumentNumber}</td><td className="text-end">{money.format(invoice.total)}</td><td><Badge bg={`${statusInfo[invoice.status][1]}-subtle`} text={statusInfo[invoice.status][1]}>{statusInfo[invoice.status][0]}</Badge></td><td>{invoice.documentReference ?? invoice.message}</td></tr>)}{!invoices.length && <tr><td colSpan={7} className="text-center text-muted py-5">No hay comprobantes que coincidan con los filtros.</td></tr>}</tbody></Table>
      {invoices.length ? <CardBody className="border-top"><TablePagination totalItems={totalItems} start={(page - 1) * pageSize + 1} end={Math.min(page * pageSize, totalItems)} itemsName="comprobantes" showInfo previousPage={() => setPage(page - 1)} canPreviousPage={page > 1} pageCount={totalPages} pageIndex={page - 1} setPageIndex={index => setPage(index + 1)} nextPage={() => setPage(page + 1)} canNextPage={page < totalPages} /></CardBody> : null}
    </Card>
    <Modal show={show} onHide={() => !saving && setShow(false)}><Form onSubmit={save}><Modal.Header closeButton><Modal.Title>Emitir comprobante</Modal.Title></Modal.Header><Modal.Body><Row className="g-3"><Form.Group as={Col} md={4}><Form.Label>Tipo</Form.Label><FormSelect value={form.type} onChange={event => { const type = event.target.value as ElectronicInvoiceInput["type"]; setForm(current => ({ ...current, type, series: type === "Invoice" ? "F001" : "B001" })); }}><option value="Receipt">Boleta</option><option value="Invoice">Factura</option></FormSelect></Form.Group><Form.Group as={Col} md={4}><Form.Label>Serie</Form.Label><Form.Control required maxLength={4} value={form.series} onChange={event => setForm(current => ({ ...current, series: event.target.value.toUpperCase() }))} /></Form.Group><Form.Group as={Col} md={4}><Form.Label>Número</Form.Label><Form.Control required type="number" min={1} value={form.number} onChange={event => setForm(current => ({ ...current, number: Number(event.target.value) }))} /></Form.Group><Form.Group as={Col} md={5}><Form.Label>Documento</Form.Label><Form.Control required maxLength={20} value={form.customerDocumentNumber} onChange={event => setForm(current => ({ ...current, customerDocumentNumber: event.target.value }))} /></Form.Group><Form.Group as={Col} md={7}><Form.Label>Cliente</Form.Label><Form.Control required maxLength={200} value={form.customerName} onChange={event => setForm(current => ({ ...current, customerName: event.target.value }))} /></Form.Group><Form.Group as={Col} md={6}><Form.Label>Total</Form.Label><Form.Control required type="number" min="0.01" step="0.01" value={form.total} onChange={event => setForm(current => ({ ...current, total: Number(event.target.value) }))} /></Form.Group><Form.Group as={Col} md={6}><Form.Label>IGV</Form.Label><Form.Control required type="number" min="0" step="0.01" value={form.taxTotal} onChange={event => setForm(current => ({ ...current, taxTotal: Number(event.target.value) }))} /></Form.Group></Row></Modal.Body><Modal.Footer><Button variant="secondary" onClick={() => setShow(false)}>Cancelar</Button><Button type="submit" disabled={saving}>{saving ? "Emitiendo..." : "Emitir"}</Button></Modal.Footer></Form></Modal>
  </Container>;
};

export default Billing;
