import { useEffect, useMemo, useState } from "react";
import { Badge, Button, Card, CardBody, CardHeader, Col, Container, ProgressBar, Row, Spinner, Table } from "react-bootstrap";
import { LuBoxes, LuCircleAlert, LuFactory, LuRefreshCw, LuShoppingBag, LuTrendingUp, LuWarehouse } from "react-icons/lu";
import { Link } from "react-router";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import { dashboardApi } from "@/helpers/api/dashboard.api";
import { useAuthContext } from "@/context/useAuthContext";
import type { DashboardData } from "@/types/dashboard";

const initialData: DashboardData = { metrics: { monthlyRevenue: 0, monthlySales: 0, pendingPurchases: 0, pendingManufacturing: 0, pendingComplaints: 0, availableStock: 0, activeVaults: 0 }, salesByMonth: [], recentSales: [], vaults: [] };
const money = new Intl.NumberFormat("es-PE", { style: "currency", currency: "PEN", maximumFractionDigits: 0 });
const number = new Intl.NumberFormat("es-PE");
const monthLabel = new Intl.DateTimeFormat("es-PE", { month: "short" });

const Dashboard = () => {
  const { user } = useAuthContext();
  const [data, setData] = useState<DashboardData>(initialData);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(false);
  const [reload, setReload] = useState(0);

  useEffect(() => {
    let active = true;
    void dashboardApi.get().then(response => { if (active) setData(response.data); })
      .catch(() => { if (active) setError(true); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [reload]);

  const metrics = data.metrics;

  const salesByMonth = useMemo(() => {
    const now = new Date();
    return Array.from({ length: 6 }, (_, index) => {
      const date = new Date(now.getFullYear(), now.getMonth() - 5 + index, 1);
      const total = data.salesByMonth.find(month => month.month === date.getMonth() + 1 && month.year === date.getFullYear())?.total ?? 0;
      return { label: monthLabel.format(date).replace(".", ""), total };
    });
  }, [data.salesByMonth]);
  const maxMonthlySales = Math.max(...salesByMonth.map(month => month.total), 1);
  const recentSales = data.recentSales;
  const firstName = user?.firstName ?? "equipo";

  return <Container fluid>
    <PageBreadcrumb title="Resumen" />
    <div className="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
      <div><h3 className="mb-1">Hola, {firstName}</h3><p className="text-muted mb-0">Este es el estado actual de la operación.</p></div>
      <Button variant="outline-primary" onClick={() => { setLoading(true); setError(false); setReload(value => value + 1); }} disabled={loading}><LuRefreshCw className="me-1" />Actualizar</Button>
    </div>
    {error ? <div className="alert alert-warning" role="alert">No se pudieron actualizar los indicadores. Inténtalo nuevamente.</div> : null}
    {loading ? <div className="text-center py-5"><Spinner animation="border" /><div className="text-muted mt-2">Cargando indicadores...</div></div> : <>
      <Row className="g-3 mb-4">
        {[
          { label: "Ventas del mes", value: money.format(metrics.monthlyRevenue), detail: `${metrics.monthlySales} operaciones`, icon: LuTrendingUp, color: "success" },
          { label: "Compras pendientes", value: number.format(metrics.pendingPurchases), detail: "por gestionar", icon: LuShoppingBag, color: "warning" },
          { label: "En fabricación", value: number.format(metrics.pendingManufacturing), detail: "órdenes pendientes", icon: LuFactory, color: "info" },
          { label: "Stock disponible", value: number.format(metrics.availableStock), detail: `${metrics.activeVaults} bóvedas activas`, icon: LuBoxes, color: "primary" },
        ].map(metric => <Col xl={3} md={6} key={metric.label}><Card className="h-100"><CardBody className="d-flex align-items-center gap-3"><div className={`rounded-circle bg-${metric.color}-subtle text-${metric.color} d-flex align-items-center justify-content-center flex-shrink-0`} style={{ width: 48, height: 48 }}><metric.icon size={23} /></div><div><div className="text-muted small">{metric.label}</div><div className="fs-3 fw-bold lh-sm">{metric.value}</div><div className="text-muted small">{metric.detail}</div></div></CardBody></Card></Col>)}
      </Row>
      <Row className="g-3 mb-4">
        <Col xl={8}><Card className="h-100"><CardHeader><h4 className="mb-1">Evolución de ventas</h4><span className="text-muted">Ingresos registrados durante los últimos seis meses</span></CardHeader><CardBody><div className="d-flex align-items-end gap-3" style={{ height: 240 }}>{salesByMonth.map(month => <div className="d-flex flex-column align-items-center justify-content-end flex-fill h-100" key={month.label}><div className="small fw-semibold mb-2">{month.total ? money.format(month.total) : "—"}</div><div className="bg-primary rounded-top w-100" title={money.format(month.total)} style={{ height: `${Math.max((month.total / maxMonthlySales) * 170, month.total ? 8 : 2)}px`, maxWidth: 64, opacity: month.total ? 1 : 0.15 }} /><div className="text-muted text-capitalize mt-2">{month.label}</div></div>)}</div></CardBody></Card></Col>
        <Col xl={4}><Card className="h-100"><CardHeader><h4 className="mb-1">Pendientes prioritarios</h4><span className="text-muted">Acciones que requieren seguimiento</span></CardHeader><CardBody className="d-flex flex-column gap-3">
          {[
            { label: "Reclamos sin responder", value: metrics.pendingComplaints, url: "/complaints", color: "danger" },
            { label: "Compras pendientes", value: metrics.pendingPurchases, url: "/purchasing", color: "warning" },
            { label: "Órdenes por fabricar", value: metrics.pendingManufacturing, url: "/manufacturing", color: "info" },
          ].map(item => <Link to={item.url} className="text-decoration-none" key={item.label}><div className="border rounded p-3 d-flex justify-content-between align-items-center"><span className="text-body fw-medium">{item.label}</span><Badge bg={`${item.color}-subtle`} text={item.color} pill>{item.value}</Badge></div></Link>)}
          {!metrics.pendingComplaints && !metrics.pendingPurchases && !metrics.pendingManufacturing ? <div className="text-center text-muted py-3"><LuCircleAlert size={28} className="mb-2" /><div>No hay pendientes críticos.</div></div> : null}
        </CardBody></Card></Col>
      </Row>
      <Row className="g-3">
        <Col xl={8}><Card><CardHeader className="d-flex justify-content-between align-items-center"><div><h4 className="mb-1">Ventas recientes</h4><span className="text-muted">Últimas operaciones registradas</span></div><Link to="/sales" className="btn btn-light btn-sm">Ver ventas</Link></CardHeader><Table responsive hover className="mb-0 align-middle"><thead><tr><th>Venta</th><th>Cliente</th><th>Fecha</th><th className="text-end">Artículos</th><th className="text-end">Total</th></tr></thead><tbody>{recentSales.map(sale => <tr key={sale.id}><td className="fw-semibold text-primary">#{sale.id}</td><td>{sale.customerName}</td><td>{new Date(sale.saleDate).toLocaleDateString("es-PE")}</td><td className="text-end">{sale.itemCount}</td><td className="text-end fw-semibold">{money.format(sale.total)}</td></tr>)}{!recentSales.length ? <tr><td colSpan={5} className="text-center text-muted py-4">Todavía no hay ventas registradas.</td></tr> : null}</tbody></Table></Card></Col>
        <Col xl={4}><Card><CardHeader><h4 className="mb-1"><LuWarehouse className="me-2" />Capacidad por bóveda</h4><span className="text-muted">Distribución del stock disponible</span></CardHeader><CardBody>{data.vaults.map(vault => { const percentage = metrics.availableStock ? Math.round((vault.availableQuantity / metrics.availableStock) * 100) : 0; return <div className="mb-3" key={vault.id}><div className="d-flex justify-content-between mb-1"><span className="fw-medium">{vault.name}</span><span className="text-muted">{number.format(vault.availableQuantity)}</span></div><ProgressBar now={percentage} aria-label={`Participación de ${vault.name}: ${percentage}%`} /></div>; })}{!data.vaults.length ? <div className="text-center text-muted py-4">No hay bóvedas activas.</div> : null}</CardBody></Card></Col>
      </Row>
    </>}
  </Container>;
};

export default Dashboard;
