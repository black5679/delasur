import { type FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import { Badge, Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Row, Table } from "react-bootstrap";
import { LuClock3, LuPlus, LuReceiptText, LuShoppingCart, LuWalletCards } from "react-icons/lu";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import ListTableState from "@/components/table/ListTableState";
import ListToolbar from "@/components/table/ListToolbar";
import TablePagination from "@/components/table/TablePagination";
import { pricingApi, salesApi } from "@/helpers/api/commercial.api";
import type { InvoiceStatus, PricingItem, Sale, SaleInput } from "@/types/commercial";
import { FormSelect } from "@/components/wrappers/Select";

const emptyForm: SaleInput = {
  invoiceType: "Receipt", series: "B001", number: 1, customerDocumentNumber: "", customerName: "",
  paymentReference: null, items: [{ itemStockId: 0, quantity: 1, unitPrice: null }],
};
const statusInfo: Record<InvoiceStatus, [string, string]> = {
  Pending: ["Pendiente", "warning"], Processing: ["Procesando", "info"], Accepted: ["Aceptado", "success"], Rejected: ["Rechazado", "danger"],
};
const statusColorById: Record<number, string> = {
  1: "warning",
  2: "info",
  3: "success",
  4: "danger",
};
const getStatusInfo = (sale: Sale): [string, string] => {
  if (sale.invoiceStatusName) {
    return [sale.invoiceStatusName, sale.invoiceStatusId == null ? "secondary" : statusColorById[sale.invoiceStatusId] ?? "secondary"];
  }

  if (typeof sale.invoiceStatus === "string" && sale.invoiceStatus in statusInfo) {
    return statusInfo[sale.invoiceStatus as InvoiceStatus];
  }

  return [sale.invoiceStatus == null ? "—" : String(sale.invoiceStatus), "secondary"];
};
const money = new Intl.NumberFormat("es-PE", { style: "currency", currency: "PEN" });

const Sales = () => {
  const [sales, setSales] = useState<Sale[]>([]);
  const [stocks, setStocks] = useState<PricingItem[]>([]);
  const [form, setForm] = useState<SaleInput>(emptyForm);
  const [show, setShow] = useState(false);
  const [saving, setSaving] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");
  const [dateFilter, setDateFilter] = useState("");
  const [page, setPage] = useState(1); const [pageSize, setPageSize] = useState(10);
  const [totalItems, setTotalItems] = useState(0); const [totalPages, setTotalPages] = useState(1);
  const [indicators, setIndicators] = useState({ count: 0, total: 0, pending: 0 });

  const load = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const salesResponse = await salesApi.get({ page, pageSize, search: search || undefined, date: dateFilter || undefined, statusId: statusFilter === "all" ? undefined : Number(statusFilter) });
      setSales(salesResponse.data.items); setTotalItems(salesResponse.data.totalItems); setTotalPages(salesResponse.data.totalPages);
    } catch {
      setError("No se pudo cargar el módulo de ventas.");
    } finally {
      setLoading(false);
    }
  }, [page, pageSize, search, dateFilter, statusFilter]);
  useEffect(() => { void load(); }, [load]);
  useEffect(() => { void pricingApi.get().then(response => setStocks(response.data.filter(item => item.stock > 0 && item.amount !== null))); }, []);
  useEffect(() => { void salesApi.getSummary().then(response => setIndicators({ count: response.data.todayCount, total: response.data.todayTotal, pending: response.data.pendingInvoices })); }, []);

  const saleTotal = useMemo(() => form.items.reduce((total, item) => {
    const stock = stocks.find(candidate => candidate.itemStockId === item.itemStockId);
    return total + (stock?.amount ?? 0) * item.quantity;
  }, 0), [form.items, stocks]);

  const updateItem = (index: number, field: "itemStockId" | "quantity", value: number) => setForm(current => ({
    ...current,
    items: current.items.map((item, itemIndex) => itemIndex === index ? { ...item, [field]: value } : item),
  }));

  const save = async (event: FormEvent) => {
    event.preventDefault();
    if (form.items.some(item => item.itemStockId <= 0 || item.quantity <= 0)) return;
    setSaving(true);
    setError("");
    try {
      await salesApi.create(form);
      setShow(false);
      setForm(emptyForm);
      await load();
    } catch {
      setError("No se pudo registrar la venta. Revisa stock, precios y numeración.");
    } finally {
      setSaving(false);
    }
  };

  return <Container fluid>
    <PageBreadcrumb title="Ventas" />
    {error ? <div className="alert alert-danger" role="alert">{error}</div> : null}
    <Row className="g-3 mb-3">
      {[
        { label: "Ventas del día", value: indicators.count.toLocaleString("es-PE"), detail: "Operaciones registradas hoy", icon: LuShoppingCart, color: "primary" },
        { label: "Total vendido hoy", value: money.format(indicators.total), detail: "Importe acumulado del día", icon: LuWalletCards, color: "success" },
        { label: "Comprobantes pendientes", value: indicators.pending.toLocaleString("es-PE"), detail: "Pendientes de procesamiento", icon: LuClock3, color: "warning" },
      ].map(indicator => <Col md={4} key={indicator.label}><Card className="h-100 mb-0"><CardBody className="d-flex justify-content-between align-items-center"><div><div className="text-uppercase text-muted fs-xs fw-semibold mb-2">{indicator.label}</div>{loading ? <span className="placeholder-glow d-block"><span className="placeholder col-6 rounded fs-3" /></span> : <h3 className="mb-1">{indicator.value}</h3>}<span className="text-muted small">{indicator.detail}</span></div><div className={`avatar-md bg-${indicator.color}-subtle text-${indicator.color} rounded-circle d-flex align-items-center justify-content-center`}><indicator.icon size={24} aria-hidden="true" /></div></CardBody></Card></Col>)}
    </Row>
    <Card>
      <CardHeader className="d-flex justify-content-between align-items-center"><div><h4 className="mb-1"><LuShoppingCart className="me-2" />Ventas registradas</h4><span className="text-muted">Registra la venta y genera su comprobante electrónico.</span></div><Button onClick={() => { setForm(emptyForm); setShow(true); }}><LuPlus className="me-1" />Nueva venta</Button></CardHeader>
      <ListToolbar search={search} onSearchChange={value => { setSearch(value); setPage(1); }} searchPlaceholder="Buscar por cliente o documento" total={totalItems} pageSize={pageSize} onPageSizeChange={value => { setPageSize(value); setPage(1); }} filters={<><Col lg={2} md={6}><Form.Control type="date" aria-label="Filtrar por fecha de venta" value={dateFilter} onChange={event => { setDateFilter(event.target.value); setPage(1); }} /></Col><Col lg={2} md={6}><FormSelect aria-label="Filtrar por estado del comprobante" value={statusFilter} onChange={event => { setStatusFilter(event.target.value); setPage(1); }}><option value="all">Todos los estados</option>{Object.values(statusInfo).map(([label], index) => <option key={label} value={index + 1}>{label}</option>)}</FormSelect></Col></>} />
      <Table responsive hover className="mb-0 align-middle"><thead><tr><th>Venta</th><th>Fecha</th><th>Cliente</th><th>Documento</th><th className="text-end">Artículos</th><th className="text-end">Total</th><th>Comprobante</th></tr></thead>
        <tbody>{!loading && sales.map(sale => {
          const [statusLabel, statusColor] = getStatusInfo(sale);
          return <tr key={sale.id}><td className="fw-semibold text-primary">#{sale.id}</td><td>{new Date(sale.saleDate).toLocaleString("es-PE")}</td><td>{sale.customerName}</td><td>{sale.customerDocumentNumber}</td><td className="text-end">{sale.itemCount}</td><td className="text-end fw-semibold">{money.format(sale.total)}</td><td>{sale.invoiceStatus != null ? <Badge bg={`${statusColor}-subtle`} text={statusColor}>{statusLabel}</Badge> : "—"}</td></tr>;
        })}<ListTableState colSpan={7} loading={loading} isEmpty={!sales.length} emptyTitle={search || statusFilter !== "all" || dateFilter ? "No encontramos ventas" : "Aún no hay ventas"} emptyDescription={search || statusFilter !== "all" || dateFilter ? "Prueba con otros criterios de búsqueda." : "Registra la primera venta para verla aquí."} /></tbody>
      </Table>
      {!loading && sales.length > 0 ? <CardBody className="border-top"><TablePagination totalItems={totalItems} start={(page - 1) * pageSize + 1} end={Math.min(page * pageSize, totalItems)} itemsName="ventas" showInfo previousPage={() => setPage(page - 1)} canPreviousPage={page > 1} pageCount={totalPages} pageIndex={page - 1} setPageIndex={index => setPage(index + 1)} nextPage={() => setPage(page + 1)} canNextPage={page < totalPages} /></CardBody> : null}
    </Card>
    <Modal show={show} onHide={() => !saving && setShow(false)} size="lg"><Form onSubmit={save}><Modal.Header closeButton><Modal.Title><LuReceiptText className="me-2" />Nueva venta</Modal.Title></Modal.Header><Modal.Body>
      <section className="mb-4" aria-labelledby="sale-client-title"><h5 id="sale-client-title" className="border-bottom pb-2 mb-3">Cliente</h5><Row className="g-3"><Form.Group as={Col} md={4}><Form.Label>Documento</Form.Label><Form.Control required maxLength={20} value={form.customerDocumentNumber} onChange={event => setForm(current => ({ ...current, customerDocumentNumber: event.target.value }))} /></Form.Group><Form.Group as={Col} md={8}><Form.Label>Nombre o razón social</Form.Label><Form.Control required maxLength={200} value={form.customerName} onChange={event => setForm(current => ({ ...current, customerName: event.target.value }))} /></Form.Group></Row></section>
      <section className="mb-4" aria-labelledby="sale-invoice-title"><h5 id="sale-invoice-title" className="border-bottom pb-2 mb-3">Comprobante</h5><Row className="g-3"><Form.Group as={Col} md={4}><Form.Label>Tipo</Form.Label><FormSelect value={form.invoiceType} onChange={event => { const invoiceType = event.target.value as SaleInput["invoiceType"]; setForm(current => ({ ...current, invoiceType, series: invoiceType === "Invoice" ? "F001" : "B001" })); }}><option value="Receipt">Boleta</option><option value="Invoice">Factura</option></FormSelect></Form.Group><Form.Group as={Col} md={4}><Form.Label>Serie</Form.Label><Form.Control required maxLength={4} value={form.series} onChange={event => setForm(current => ({ ...current, series: event.target.value.toUpperCase() }))} /></Form.Group><Form.Group as={Col} md={4}><Form.Label>Número</Form.Label><Form.Control required type="number" min={1} value={form.number} onChange={event => setForm(current => ({ ...current, number: Number(event.target.value) }))} /></Form.Group><Form.Group as={Col} md={12}><Form.Label>Referencia de pago</Form.Label><Form.Control maxLength={100} placeholder="Opcional" value={form.paymentReference ?? ""} onChange={event => setForm(current => ({ ...current, paymentReference: event.target.value || null }))} /></Form.Group></Row></section>
      <section aria-labelledby="sale-items-title"><h5 id="sale-items-title" className="border-bottom pb-2 mb-3">Artículos</h5>{form.items.map((item, index) => { const selected = stocks.find(stock => stock.itemStockId === item.itemStockId); return <Row className="g-2 mb-2 align-items-center" key={index}><Col md={7}><FormSelect aria-label={`Artículo ${index + 1}`} required value={item.itemStockId} onChange={event => updateItem(index, "itemStockId", Number(event.target.value))}><option value={0}>Seleccionar existencia</option>{stocks.map(stock => <option key={stock.itemStockId} value={stock.itemStockId}>{stock.name} · {stock.vaultName} · {money.format(stock.amount ?? 0)} · Stock {stock.stock}</option>)}</FormSelect></Col><Col md={2}><Form.Control aria-label={`Cantidad del artículo ${index + 1}`} required type="number" min={1} max={selected?.stock} value={item.quantity} onChange={event => updateItem(index, "quantity", Number(event.target.value))} /></Col><Col md={2} className="text-end fw-semibold">{money.format((selected?.amount ?? 0) * item.quantity)}</Col><Col md={1}><Button variant="outline-danger" aria-label={`Quitar artículo ${index + 1}`} title="Quitar" className="w-100 px-2" disabled={form.items.length === 1} onClick={() => setForm(current => ({ ...current, items: current.items.filter((_, itemIndex) => itemIndex !== index) }))}>×</Button></Col></Row>; })}
      <Button variant="outline-primary" size="sm" onClick={() => setForm(current => ({ ...current, items: [...current.items, { itemStockId: 0, quantity: 1, unitPrice: null }] }))}>Agregar artículo</Button></section>
      <div className="bg-light rounded p-3 mt-4 d-flex justify-content-between align-items-center"><div><div className="fw-semibold">Total de la venta</div><span className="text-muted small">Calculado con los precios vigentes</span></div><strong className="fs-3 text-primary">{money.format(saleTotal)}</strong></div>
    </Modal.Body><Modal.Footer><Button variant="secondary" onClick={() => setShow(false)} disabled={saving}>Cancelar</Button><Button type="submit" disabled={saving || saleTotal <= 0}>{saving ? "Registrando..." : `Registrar por ${money.format(saleTotal)}`}</Button></Modal.Footer></Form></Modal>
  </Container>;
};

export default Sales;
