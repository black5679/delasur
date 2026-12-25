import { useCallback, useEffect, useMemo, useState } from "react";
import { Alert, Badge, Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Row, Spinner, Table } from "react-bootstrap";
import { LuPackageCheck, LuPlus, LuRefreshCw, LuTrash2 } from "react-icons/lu";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import { receivingApi } from "@/helpers/api/receiving.api";
import { vaultsApi } from "@/helpers/api/vaults.api";
import type { PendingPurchase, PendingPurchaseItem } from "@/types/receiving";
import type { Vault } from "@/types/vault";
import { FormSelect } from "@/components/wrappers/Select";

type Allocation = { vaultId: number; quantity: number };
type Allocations = Record<number, Allocation[]>;
const formatDate = (value: string) => new Intl.DateTimeFormat("es-PE").format(new Date(value));

const Receiving = () => {
  const [purchases, setPurchases] = useState<PendingPurchase[]>([]);
  const [vaults, setVaults] = useState<Vault[]>([]);
  const [selected, setSelected] = useState<PendingPurchase | null>(null);
  const [allocations, setAllocations] = useState<Allocations>({});
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [formError, setFormError] = useState("");
  const [search, setSearch] = useState("");
  const [dateFilter, setDateFilter] = useState("");

  const load = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const [purchaseResponse, vaultResponse] = await Promise.all([
        receivingApi.getPendingPurchases(), vaultsApi.get(),
      ]);
      setPurchases(purchaseResponse.data);
      setVaults(vaultResponse.data.filter(vault => vault.isActive));
    } catch {
      setError("No se pudieron cargar las compras pendientes y las bóvedas.");
    } finally { setLoading(false); }
  }, []);

  useEffect(() => { void load(); }, [load]);
  const filteredPurchases = useMemo(() => { const term = search.trim().toLocaleLowerCase("es"); return purchases.filter(purchase => (!term || [purchase.documentNumber, purchase.supplierName, purchase.id].some(value => String(value).toLocaleLowerCase("es").includes(term))) && (!dateFilter || purchase.purchaseDate.slice(0, 10) === dateFilter)); }, [purchases, search, dateFilter]);

  const openReceipt = (purchase: PendingPurchase) => {
    setSelected(purchase);
    setAllocations(Object.fromEntries(purchase.items.map(item => [
      item.purchaseItemId, [{ vaultId: 0, quantity: item.pendingQuantity }],
    ])));
    setFormError("");
  };

  const updateAllocation = (purchaseItemId: number, index: number, patch: Partial<Allocation>) =>
    setAllocations(current => ({ ...current, [purchaseItemId]: current[purchaseItemId].map((allocation, allocationIndex) =>
      allocationIndex === index ? { ...allocation, ...patch } : allocation) }));

  const addAllocation = (item: PendingPurchaseItem) => {
    const assigned = (allocations[item.purchaseItemId] ?? []).reduce((sum, allocation) => sum + allocation.quantity, 0);
    setAllocations(current => ({ ...current, [item.purchaseItemId]: [
      ...(current[item.purchaseItemId] ?? []), { vaultId: 0, quantity: Math.max(0, item.pendingQuantity - assigned) },
    ] }));
  };

  const removeAllocation = (purchaseItemId: number, index: number) =>
    setAllocations(current => ({ ...current, [purchaseItemId]: current[purchaseItemId].filter((_, allocationIndex) => allocationIndex !== index) }));

  const confirm = async () => {
    if (!selected) return;
    for (const item of selected.items) {
      const itemAllocations = allocations[item.purchaseItemId] ?? [];
      const assigned = itemAllocations.reduce((sum, allocation) => sum + allocation.quantity, 0);
      const vaultIds = itemAllocations.map(allocation => allocation.vaultId);
      if (!itemAllocations.length || itemAllocations.some(allocation => allocation.vaultId <= 0 || allocation.quantity <= 0)) {
        setFormError(`Completa la bóveda y cantidad para ${item.name}.`); return;
      }
      if (new Set(vaultIds).size !== vaultIds.length) {
        setFormError(`${item.name} no puede repetir la misma bóveda.`); return;
      }
      if (assigned !== item.pendingQuantity) {
        setFormError(`Debes distribuir exactamente ${item.pendingQuantity} unidades de ${item.name}.`); return;
      }
    }
    setSaving(true); setFormError("");
    try {
      await receivingApi.register({ purchaseId: selected.id, items: selected.items.flatMap(item =>
        allocations[item.purchaseItemId].map(allocation => ({ ...allocation, purchaseItemId: item.purchaseItemId, itemId: item.itemId, price: item.price }))) });
      setSelected(null);
      await load();
    } catch { setFormError("No se pudo confirmar la entrada. Revisa las cantidades pendientes e inténtalo nuevamente."); }
    finally { setSaving(false); }
  };

  return <Container fluid>
    <PageBreadcrumb title="Entrada de mercadería" />
    <Row className="g-3 mb-4">
      <Col md={6}><Card><CardBody><div className="text-muted">Compras pendientes</div><div className="fs-2 fw-bold">{purchases.length}</div></CardBody></Card></Col>
      <Col md={6}><Card><CardBody><div className="text-muted">Unidades por recibir</div><div className="fs-2 fw-bold">{purchases.flatMap(p => p.items).reduce((sum, item) => sum + item.pendingQuantity, 0)}</div></CardBody></Card></Col>
    </Row>
    {error && <Alert variant="danger">{error}</Alert>}
    <Card>
      <CardHeader className="d-flex justify-content-between align-items-center">
        <div><h4 className="mb-1">Compras confirmadas</h4><span className="text-muted">Selecciona una compra para distribuir sus ítems entre bóvedas.</span></div>
        <Button variant="outline-primary" onClick={() => void load()} disabled={loading}><LuRefreshCw className="me-1" />Actualizar</Button>
      </CardHeader>
      <CardHeader className="border-top"><Row className="g-2"><Col md={8}><Form.Control type="search" placeholder="Buscar por documento, proveedor o compra" value={search} onChange={event => setSearch(event.target.value)} /></Col><Col md={4}><Form.Control type="date" aria-label="Filtrar por fecha de compra" value={dateFilter} onChange={event => setDateFilter(event.target.value)} /></Col></Row></CardHeader>
      <Table responsive hover className="mb-0 align-middle">
        <thead><tr><th>Documento</th><th>Proveedor</th><th>Fecha</th><th>Ítems pendientes</th><th className="text-end">Unidades</th><th className="text-end">Acción</th></tr></thead>
        <tbody>
          {loading && <tr><td colSpan={6} className="text-center py-5"><Spinner size="sm" className="me-2" />Cargando...</td></tr>}
          {!loading && filteredPurchases.map(purchase => <tr key={purchase.id}><td><strong>{purchase.documentNumber}</strong><div className="small text-muted">Compra #{purchase.id}</div></td><td>{purchase.supplierName}</td><td>{formatDate(purchase.purchaseDate)}</td><td>{purchase.items.length}</td><td className="text-end fw-semibold">{purchase.items.reduce((sum, item) => sum + item.pendingQuantity, 0)}</td><td className="text-end"><Button onClick={() => openReceipt(purchase)} disabled={!vaults.length}><LuPackageCheck className="me-1" />Recibir</Button></td></tr>)}
          {!loading && !filteredPurchases.length && <tr><td colSpan={6} className="text-center text-muted py-5">No hay compras pendientes que coincidan con los filtros.</td></tr>}
        </tbody>
      </Table>
    </Card>

    <Modal show={Boolean(selected)} onHide={() => !saving && setSelected(null)} size="xl" scrollable centered>
      <Modal.Header closeButton><div><Modal.Title>Entrada de mercadería</Modal.Title><div className="text-muted">{selected?.documentNumber} · {selected?.supplierName}</div></div></Modal.Header>
      <Modal.Body>
        {formError && <Alert variant="danger">{formError}</Alert>}
        {selected?.items.map(item => {
          const assigned = (allocations[item.purchaseItemId] ?? []).reduce((sum, allocation) => sum + allocation.quantity, 0);
          return <Card className="mb-3" key={item.purchaseItemId}><CardHeader className="d-flex justify-content-between align-items-center"><div><strong>{item.name}</strong><div className="small text-muted">{item.length} × {item.width} × {item.height} {item.measurementUnitSymbol} · {item.carat} ct</div><div className="small text-muted">Comprado: {item.purchasedQuantity} · Recibido: {item.receivedQuantity} · Pendiente: {item.pendingQuantity}</div></div><Badge bg={assigned === item.pendingQuantity ? "success" : "warning"}>{assigned} / {item.pendingQuantity}</Badge></CardHeader><CardBody>
            {(allocations[item.purchaseItemId] ?? []).map((allocation, index) => <Row className="g-2 mb-2 align-items-end" key={index}>
              <Col md={7}><Form.Label>Bóveda</Form.Label><FormSelect value={allocation.vaultId} onChange={event => updateAllocation(item.purchaseItemId, index, { vaultId: Number(event.target.value) })}><option value={0}>Seleccionar bóveda</option>{vaults.map(vault => <option key={vault.id} value={vault.id}>{vault.name} — {vault.vaultTypeName}</option>)}</FormSelect></Col>
              <Col md={3}><Form.Label>Cantidad</Form.Label><Form.Control type="number" min={1} max={item.pendingQuantity} value={allocation.quantity} onChange={event => updateAllocation(item.purchaseItemId, index, { quantity: Number(event.target.value) })} /></Col>
              <Col md={2}><Button variant="outline-danger" className="w-100" onClick={() => removeAllocation(item.purchaseItemId, index)} disabled={(allocations[item.purchaseItemId] ?? []).length === 1}><LuTrash2 /> Quitar</Button></Col>
            </Row>)}
            <Button size="sm" variant="outline-primary" onClick={() => addAllocation(item)}><LuPlus className="me-1" />Otra bóveda</Button>
          </CardBody></Card>;
        })}
      </Modal.Body>
      <Modal.Footer><Button variant="secondary" onClick={() => setSelected(null)} disabled={saving}>Cancelar</Button><Button onClick={() => void confirm()} disabled={saving || !vaults.length}>{saving ? "Confirmando..." : "Confirmar entrada y mover stock"}</Button></Modal.Footer>
    </Modal>
  </Container>;
};

export default Receiving;
