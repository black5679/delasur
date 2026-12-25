import { type FormEvent, useCallback, useEffect, useState } from "react";
import { Badge, Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Row, Table } from "react-bootstrap";
import { LuFactory, LuPlus } from "react-icons/lu";
import { TbCheck, TbEdit, TbTrash } from "react-icons/tb";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import { manufacturingApi } from "@/helpers/api/manufacturing.api";
import { productManagementApi } from "@/helpers/api/product-management.api";
import { vaultsApi } from "@/helpers/api/vaults.api";
import type { ManufacturingInput, ManufacturingOrder, RawMaterialStock } from "@/types/manufacturing";
import type { ManagedProduct } from "@/types/product-management";
import type { Vault } from "@/types/vault";
import TablePagination from "@/components/table/TablePagination";
import { FormSelect } from "@/components/wrappers/Select";

const emptyForm: ManufacturingInput = {
  productId: 0,
  destinationVaultId: 0,
  quantity: 1,
  notes: null,
  materials: [],
};

const statusInfo = {
  Pending: ["Pendiente", "info"],
  Confirmed: ["Confirmada", "success"],
  Cancelled: ["Cancelada", "secondary"],
} as const;

const Manufacturing = () => {
  const [orders, setOrders] = useState<ManufacturingOrder[]>([]);
  const [products, setProducts] = useState<ManagedProduct[]>([]);
  const [vaults, setVaults] = useState<Vault[]>([]);
  const [stocks, setStocks] = useState<RawMaterialStock[]>([]);
  const [form, setForm] = useState<ManufacturingInput>(emptyForm);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [show, setShow] = useState(false);
  const [error, setError] = useState("");
  const [validationErrors, setValidationErrors] = useState<string[]>([]);
  const [saving, setSaving] = useState(false);
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");
  const [page, setPage] = useState(1), [pageSize, setPageSize] = useState(10), [totalItems, setTotalItems] = useState(0), [totalPages, setTotalPages] = useState(1);

  const load = useCallback(async () => {
    try {
      const [ordersResponse, productsResponse, vaultsResponse, stocksResponse] = await Promise.all([
        manufacturingApi.get({ page, pageSize, search: search || undefined, status: statusFilter === "all" ? undefined : statusFilter }),
        productManagementApi.get(),
        vaultsApi.get(),
        manufacturingApi.getMaterials(),
      ]);
      setOrders(ordersResponse.data.items); setTotalItems(ordersResponse.data.totalItems); setTotalPages(ordersResponse.data.totalPages);
      setProducts(productsResponse.data);
      setVaults(vaultsResponse.data);
      setStocks(stocksResponse.data);
    } catch {
      setError("No se pudo cargar el módulo de fabricación.");
    }
  }, [page, pageSize, search, statusFilter]);

  useEffect(() => {
    void load();
  }, [load]);

  const openNew = () => {
    setEditingId(null);
    setForm(emptyForm);
    setError("");
    setValidationErrors([]);
    setShow(true);
  };

  const openEdit = (order: ManufacturingOrder) => {
    const product = products.find(value => value.id === order.productId);
    setEditingId(order.id);
    setForm({
      productId: order.productId,
      destinationVaultId: order.destinationVaultId,
      quantity: order.quantity,
      notes: order.notes,
      materials: product ? Array.from(new Set(product.materials.map(value => value.itemId))).map(itemId => {
        const recipeMaterials = product.materials.filter(value => value.itemId === itemId);
        const material = order.materials.find(value => value.itemId === itemId);
        return {
          itemStockId: material?.itemStockId ?? 0,
          quantity: material?.quantity ?? recipeMaterials.reduce((sum, value) => sum + value.quantity, 0) * order.quantity,
        };
      }) : [],
    });
    setError("");
    setValidationErrors([]);
    setShow(true);
  };

  const validateForm = () => {
    const errors: string[] = [];
    const product = products.find(value => value.id === form.productId && value.isActive);
    const destinationVault = vaults.find(value =>
      value.id === form.destinationVaultId && value.isActive && value.vaultTypeCode === "FINISHED");
    if (!product) errors.push("Selecciona un producto activo.");
    else if (!product.materials.length) errors.push("El producto seleccionado no tiene una receta de fabricación.");
    if (!destinationVault) errors.push("Selecciona una bóveda activa de productos terminados.");
    if (!Number.isInteger(form.quantity) || form.quantity < 1) errors.push("La cantidad debe ser un número entero mayor que cero.");
    form.materials.forEach((line, index) => {
      const stock = stocks.find(value => value.itemStockId === line.itemStockId);
      const recipe = recipeMaterials[index];
      const availableStocks = recipe ? stocks.filter(value => value.itemId === recipe.itemId) : [];
      if (!stock && availableStocks.length === 0) {
        errors.push(`${recipe?.name ?? `Materia prima ${index + 1}`}: no tiene existencias disponibles.`);
      } else if (!stock && !availableStocks.some(value => value.availableQuantity >= line.quantity)) {
        const total = availableStocks.reduce((sum, value) => sum + value.availableQuantity, 0);
        errors.push(`${recipe?.name ?? `Materia prima ${index + 1}`}: se requieren ${line.quantity} y ninguna existencia tiene stock suficiente (total disponible: ${total}).`);
      } else if (!stock) errors.push(`Selecciona una existencia para ${recipe?.name ?? `la materia prima ${index + 1}`}.`);
      else if (stock.availableQuantity < line.quantity) {
        errors.push(`${stock.name}: se requieren ${line.quantity} y solo hay ${stock.availableQuantity}.`);
      }
    });
    const selectedStockIds = form.materials.map(value => value.itemStockId).filter(value => value > 0);
    if (new Set(selectedStockIds).size !== selectedStockIds.length) {
      errors.push("No se puede seleccionar la misma existencia más de una vez.");
    }
    return errors;
  };
  const save = async (event: FormEvent) => {
    event.preventDefault();
    const errors = validateForm();
    setValidationErrors(errors);
    if (errors.length) return;
    setSaving(true);
    try {
      if (editingId) await manufacturingApi.update(editingId, form);
      else await manufacturingApi.create(form);
      setShow(false);
      await load();
    } catch {
      setError("No se pudo guardar la orden. Revisa producto, bóveda y materias primas.");
    } finally {
      setSaving(false);
    }
  };

  const confirmOrder = async (order: ManufacturingOrder) => {
    if (!confirm("Al confirmar se descontarán las materias primas y se ingresará el producto terminado. ¿Continuar?")) return;
    try {
      await manufacturingApi.confirm(order.id);
      await load();
    } catch {
      setError("No se pudo confirmar: revisa el stock disponible de las materias primas.");
    }
  };

  const remove = async (order: ManufacturingOrder) => {
    if (!confirm(`¿Cancelar la orden pendiente #${order.id}?`)) return;
    try {
      await manufacturingApi.delete(order.id);
      await load();
    } catch {
      setError("Solo se pueden cancelar órdenes pendientes.");
    }
  };

  const updateMaterial = (index: number, key: "itemStockId" | "quantity", value: number) => {
    setForm(current => ({
      ...current,
      materials: current.materials.map((line, lineIndex) =>
        lineIndex === index ? { ...line, [key]: value } : line),
    }));
  };

  const buildRecipe = (productId: number, quantity: number) => {
    const product = products.find(value => value.id === productId);
    if (!product) return [];
    return Array.from(new Set(product.materials.map(value => value.itemId))).map(itemId => {
      const requiredQuantity = product.materials
        .filter(value => value.itemId === itemId)
        .reduce((sum, value) => sum + value.quantity, 0) * quantity;
      const availableStock = stocks.find(stock =>
        stock.itemId === itemId && stock.availableQuantity >= requiredQuantity);
      return { itemStockId: availableStock?.itemStockId ?? 0, quantity: requiredQuantity };
    });
  };

  const selectedProduct = products.find(product => product.id === form.productId);
  const recipeMaterials = selectedProduct
    ? Array.from(new Set(selectedProduct.materials.map(material => material.itemId))).map(itemId => {
        const lines = selectedProduct.materials.filter(material => material.itemId === itemId);
        return {
          itemId,
          name: lines[0]?.name ?? `Materia prima #${itemId}`,
          slots: Array.from(new Set(lines.map(line => line.slotName || line.slotTypeName))).join(", "),
        };
      })
    : [];
  const hasUnavailableMaterial = form.materials.some((line, index) => {
    const recipe = recipeMaterials[index];
    return !recipe || !stocks.some(stock =>
      stock.itemId === recipe.itemId && stock.availableQuantity >= line.quantity);
  });

  const selectProduct = (productId: number) => {
    setForm(current => ({
      ...current,
      productId,
      materials: buildRecipe(productId, current.quantity),
    }));
  };

  const changeQuantity = (quantity: number) => {
    setForm(current => ({
      ...current,
      quantity,
      materials: buildRecipe(current.productId, quantity),
    }));
  };

  return (
    <Container fluid>
      <PageBreadcrumb title="Fabricación" />
      <Row className="g-3 mb-4">
        {(["Pending", "Confirmed"] as const).map(status => (
          <Col md={6} key={status}>
            <Card><CardBody>
              <div className="text-muted">{statusInfo[status][0]}</div>
              <div className="fs-2 fw-bold">{orders.filter(order => order.status === status).length}</div>
            </CardBody></Card>
          </Col>
        ))}
      </Row>
      {error && <div className="alert alert-danger">{error}</div>}
      <Card>
        <CardHeader className="d-flex justify-content-between align-items-center">
          <div>
            <h4 className="mb-1"><LuFactory className="me-2" />Órdenes de fabricación</h4>
            <span className="text-muted">El stock se descuenta únicamente al confirmar.</span>
          </div>
          <Button onClick={openNew}><LuPlus className="me-1" />Nueva orden</Button>
        </CardHeader>
        <CardHeader className="border-top"><Row className="g-2"><Col md={7}><Form.Control type="search" placeholder="Buscar por producto o bóveda" value={search} onChange={event => { setSearch(event.target.value); setPage(1); }} /></Col><Col md={3}><FormSelect aria-label="Filtrar por estado" value={statusFilter} onChange={event => { setStatusFilter(event.target.value); setPage(1); }}><option value="all">Todos los estados</option>{Object.entries(statusInfo).map(([value, [label]]) => <option key={value} value={value}>{label}</option>)}</FormSelect></Col><Col md={2}><FormSelect aria-label="Registros por página" value={pageSize} onChange={event => { setPageSize(Number(event.target.value)); setPage(1); }}><option>10</option><option>25</option><option>50</option></FormSelect></Col></Row></CardHeader>
        <Table responsive hover className="mb-0 align-middle">
          <thead><tr><th>Orden</th><th>Producto</th><th>Destino</th><th className="text-end">Cantidad</th><th>Materias primas</th><th>Estado</th><th className="text-end">Acciones</th></tr></thead>
          <tbody>
            {orders.map(order => (
              <tr key={order.id}>
                <td className="fw-semibold text-primary">#{order.id.toString().padStart(5, "0")}</td>
                <td>{order.productName}</td><td>{order.destinationVaultName}</td>
                <td className="text-end fw-semibold">{order.quantity}</td>
                <td>{order.materials.length} líneas</td>
                <td><Badge bg={`${statusInfo[order.status][1]}-subtle`} text={statusInfo[order.status][1]}>{statusInfo[order.status][0]}</Badge></td>
                <td className="text-end">
                  {order.status === "Pending" && <>
                    <Button variant="light" size="sm" onClick={() => openEdit(order)} title="Editar"><TbEdit /></Button>{" "}
                    <Button variant="success" size="sm" onClick={() => void confirmOrder(order)}><TbCheck className="me-1" />Confirmar</Button>{" "}
                    <Button variant="light" size="sm" onClick={() => void remove(order)} title="Cancelar"><TbTrash /></Button>
                  </>}
                  {order.status === "Confirmed" && <span className="text-muted small">Finalizada</span>}
                  {order.status === "Cancelled" && <span className="text-muted small">Cancelada</span>}
                </td>
              </tr>
            ))}
            {!orders.length && <tr><td colSpan={7} className="text-center text-muted py-5">No hay órdenes que coincidan con los filtros.</td></tr>}
          </tbody>
        </Table>
        {orders.length ? <CardBody className="border-top"><TablePagination totalItems={totalItems} start={(page - 1) * pageSize + 1} end={Math.min(page * pageSize, totalItems)} itemsName="órdenes" showInfo previousPage={() => setPage(page - 1)} canPreviousPage={page > 1} pageCount={totalPages} pageIndex={page - 1} setPageIndex={index => setPage(index + 1)} nextPage={() => setPage(page + 1)} canNextPage={page < totalPages} /></CardBody> : null}
      </Card>
      <Modal show={show} onHide={() => !saving && setShow(false)} size="lg">
        <Form onSubmit={save}>
          <Modal.Header closeButton><Modal.Title>{editingId ? "Editar orden pendiente" : "Nueva orden de fabricación"}</Modal.Title></Modal.Header>
          <Modal.Body>
            {validationErrors.length > 0 && (
              <div className="alert alert-danger">
                <div className="fw-semibold mb-1">Corrige lo siguiente:</div>
                <ul className="mb-0">
                  {validationErrors.map(message => <li key={message}>{message}</li>)}
                </ul>
              </div>
            )}            <Row className="g-3 mb-4">
              <Form.Group as={Col} md={5}><Form.Label>Producto terminado</Form.Label>
                <FormSelect required value={form.productId} onChange={event => selectProduct(Number(event.target.value))}>
                  <option value={0}>Seleccionar producto</option>
                  {products.filter(product => product.isActive).map(product => <option key={product.id} value={product.id}>{product.name}</option>)}
                </FormSelect><Form.Text>Los productos nuevos se crean desde el módulo Productos.</Form.Text>
              </Form.Group>
              <Form.Group as={Col} md={5}><Form.Label>Bóveda destino</Form.Label>
                <FormSelect required value={form.destinationVaultId} onChange={event => setForm(current => ({ ...current, destinationVaultId: Number(event.target.value) }))}>
                  <option value={0}>Seleccionar bóveda</option>
                  {vaults.filter(vault => vault.isActive && vault.vaultTypeCode === "FINISHED").map(vault => <option key={vault.id} value={vault.id}>{vault.name}</option>)}
                </FormSelect>
              </Form.Group>
              <Form.Group as={Col} md={2}><Form.Label>Cantidad</Form.Label>
                <Form.Control required type="number" min={1} value={form.quantity} onChange={event => changeQuantity(Number(event.target.value))} />
              </Form.Group>
            </Row>
            <div className="mb-2"><h5 className="mb-0">Materias primas</h5><small className="text-muted">La receta se carga desde el producto; selecciona la existencia que se consumirá.</small></div>
            {!selectedProduct && <div className="border rounded bg-light text-muted px-3 py-3 mb-2">
              Selecciona un producto terminado para cargar su receta de fabricación.
            </div>}
            {form.materials.map((line, index) => (
              <Row className="g-2 mb-2" key={index}>
                <Col md={9}>{(() => {
                  const recipe = recipeMaterials[index];
                  const materialStocks = stocks.filter(stock => stock.itemId === recipe?.itemId);
                  const hasSufficientStock = materialStocks.some(stock => stock.availableQuantity >= line.quantity);
                  return <>
                    <FormSelect required value={line.itemStockId} isInvalid={!hasSufficientStock} onChange={event => updateMaterial(index, "itemStockId", Number(event.target.value))}>
                      <option value={0}>{hasSufficientStock ? `Seleccionar existencia para ${recipe?.name ?? "la materia prima"}` : `Sin stock suficiente para ${recipe?.name ?? "la materia prima"}`}</option>
                      {materialStocks.map(stock => <option disabled={stock.availableQuantity < line.quantity} key={stock.itemStockId} value={stock.itemStockId}>{stock.name} · {stock.vaultName} · Disponible {stock.availableQuantity}{stock.availableQuantity < line.quantity ? " (insuficiente)" : ""}</option>)}
                    </FormSelect>
                    <Form.Text className={hasSufficientStock ? "text-muted" : "text-danger"}>
                      {hasSufficientStock ? recipe?.slots : `${recipe?.name ?? "Esta materia prima"}: requiere ${line.quantity} y no tiene una existencia con cantidad suficiente.`}
                    </Form.Text>
                  </>;
                })()}</Col>
                <Col md={3}><Form.Control readOnly value={line.quantity} /></Col>
              </Row>
            ))}
            <Form.Group className="mt-3"><Form.Label>Observaciones</Form.Label>
              <Form.Control as="textarea" maxLength={500} value={form.notes ?? ""} onChange={event => setForm(current => ({ ...current, notes: event.target.value || null }))} />
            </Form.Group>
          </Modal.Body>
          <Modal.Footer><Button variant="secondary" onClick={() => setShow(false)}>Cancelar</Button><Button type="submit" disabled={saving || !selectedProduct || form.materials.length === 0 || hasUnavailableMaterial}>{saving ? "Guardando..." : "Guardar orden"}</Button></Modal.Footer>
        </Form>
      </Modal>
    </Container>
  );
};

export default Manufacturing;
