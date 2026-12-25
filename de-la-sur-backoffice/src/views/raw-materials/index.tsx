import { type FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import { Alert, Badge, Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Row, Spinner } from "react-bootstrap";
import { LuGem, LuPlus, LuRefreshCw, LuSearch } from "react-icons/lu";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import { rawMaterialsApi } from "@/helpers/api/raw-materials.api";
import type { RawMaterial, RawMaterialCatalogs, RawMaterialStock } from "@/types/raw-materials";
import { FormSelect } from "@/components/wrappers/Select";

const emptyCatalogs: RawMaterialCatalogs = { clarities: [], colors: [], cuts: [], gemSubcategories: [], metalSubcategories: [], purities: [] };
const emptyForm = { type: "Gem" as "Gem" | "Metal", name: "", description: "", colorId: 0, clarityId: 0, cutId: 0, gemSubcategoryId: 0, purityId: 0, metalSubcategoryId: 0 };

const stockNumber = new Intl.NumberFormat("es-PE", { maximumFractionDigits: 2 });
const stockDimensions = (stock: RawMaterialStock) =>
  `Largo ${stockNumber.format(stock.length)} · Ancho ${stockNumber.format(stock.width)} · Alto ${stockNumber.format(stock.height)}`;

const RawMaterials = () => {
  const [materials, setMaterials] = useState<RawMaterial[]>([]);
  const [catalogs, setCatalogs] = useState<RawMaterialCatalogs>(emptyCatalogs);
  const [form, setForm] = useState(emptyForm);
  const [search, setSearch] = useState("");
  const [typeFilter, setTypeFilter] = useState<"All" | "Gem" | "Metal">("All");
  const [statusFilter, setStatusFilter] = useState("all");
  const [stockFilter, setStockFilter] = useState("all");
  const [show, setShow] = useState(false);
  const [selectedMaterial, setSelectedMaterial] = useState<RawMaterial | null>(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [formError, setFormError] = useState("");

  const load = useCallback(async () => {
    setLoading(true); setError("");
    try {
      const [materialResponse, catalogResponse] = await Promise.all([rawMaterialsApi.get(), rawMaterialsApi.getCatalogs()]);
      setMaterials(materialResponse.data); setCatalogs(catalogResponse.data);
    } catch { setError("No se pudo cargar el catálogo de materias primas."); }
    finally { setLoading(false); }
  }, []);
  useEffect(() => { void load(); }, [load]);

  const filtered = useMemo(() => {
    const term = search.trim().toLocaleLowerCase("es");
    return materials.filter(material => (typeFilter === "All" || material.type === typeFilter)
      && (statusFilter === "all" || String(material.isActive) === statusFilter)
      && (stockFilter === "all" || (stockFilter === "available" ? material.totalStock > 0 : material.totalStock === 0))
      && (!term || [material.name, material.classification, material.color, material.quality]
        .some(value => value.toLocaleLowerCase("es").includes(term))));
  }, [materials, search, typeFilter, statusFilter, stockFilter]);

  const generatedName = useMemo(() => {
    const color = catalogs.colors.find(value => value.id === form.colorId)?.name;
    if (form.type === "Gem") {
      const subcategory = catalogs.gemSubcategories.find(value => value.id === form.gemSubcategoryId)?.name;
      const clarity = catalogs.clarities.find(value => value.id === form.clarityId)?.code;
      const cut = catalogs.cuts.find(value => value.id === form.cutId)?.name;
      return [subcategory, color, clarity, cut].filter(Boolean).join(" · ");
    }
    const subcategory = catalogs.metalSubcategories.find(value => value.id === form.metalSubcategoryId)?.name;
    const purity = catalogs.purities.find(value => value.id === form.purityId)?.code;
    return [subcategory, color, purity].filter(Boolean).join(" · ");
  }, [catalogs, form.clarityId, form.colorId, form.cutId, form.gemSubcategoryId,
    form.metalSubcategoryId, form.purityId, form.type]);

  const openNew = () => {
    setForm({ ...emptyForm, colorId: catalogs.colors[0]?.id ?? 0,
      clarityId: catalogs.clarities[0]?.id ?? 0, cutId: catalogs.cuts[0]?.id ?? 0,
      gemSubcategoryId: catalogs.gemSubcategories[0]?.id ?? 0,
      metalSubcategoryId: catalogs.metalSubcategories[0]?.id ?? 0,
      purityId: catalogs.purities[0]?.id ?? 0 });
    setFormError(""); setShow(true);
  };

  const save = async (event: FormEvent) => {
    event.preventDefault(); setSaving(true); setFormError("");
    try {
      if (form.type === "Gem") await rawMaterialsApi.createGem({ name: generatedName, description: form.description || null,
        colorId: form.colorId, clarityId: form.clarityId, cutId: form.cutId, gemSubcategoryId: form.gemSubcategoryId });
      else await rawMaterialsApi.createMetal({ name: generatedName, description: form.description || null,
        colorId: form.colorId, purityId: form.purityId, metalSubcategoryId: form.metalSubcategoryId });
      setShow(false); await load();
    } catch { setFormError("No se pudo registrar. Verifica los catálogos y que el nombre no esté repetido."); }
    finally { setSaving(false); }
  };

  const gems = materials.filter(material => material.type === "Gem").length;
  const metals = materials.filter(material => material.type === "Metal").length;
  return <Container fluid>
    <PageBreadcrumb title="Materias primas" />
    <Row className="g-3 mb-4">
      <Col md={4}><Card><CardBody><div className="text-muted">Materias primas</div><div className="fs-2 fw-bold">{materials.length}</div></CardBody></Card></Col>
      <Col md={4}><Card><CardBody><div className="text-muted">Gemas / Metales</div><div className="fs-2 fw-bold">{gems} / {metals}</div></CardBody></Card></Col>
      <Col md={4}><Card><CardBody><div className="text-muted">Unidades en stock</div><div className="fs-2 fw-bold">{materials.reduce((sum, material) => sum + material.totalStock, 0)}</div></CardBody></Card></Col>
    </Row>
    {error && <Alert variant="danger">{error}</Alert>}
    <Card className="raw-material-tray">
      <CardHeader className="raw-material-toolbar">
        <div className="raw-material-heading"><span className="raw-material-eyebrow">Inventario y catálogo</span><h4>Materias primas</h4><p>Consulta especificaciones y existencias por bóveda.</p></div>
        <div className="raw-material-actions">
          <div className="raw-material-search"><LuSearch /><Form.Control placeholder="Buscar por nombre, color o calidad" value={search} onChange={event => setSearch(event.target.value)} /></div>
          <FormSelect aria-label="Filtrar por tipo" value={typeFilter} onChange={event => setTypeFilter(event.target.value as typeof typeFilter)}><option value="All">Todos los tipos</option><option value="Gem">Gemas</option><option value="Metal">Metales</option></FormSelect>
          <FormSelect aria-label="Filtrar por stock" value={stockFilter} onChange={event => setStockFilter(event.target.value)}><option value="all">Todo el stock</option><option value="available">Con stock</option><option value="empty">Sin stock</option></FormSelect>
          <FormSelect aria-label="Filtrar por estado" value={statusFilter} onChange={event => setStatusFilter(event.target.value)}><option value="all">Todos los estados</option><option value="true">Activos</option><option value="false">Inactivos</option></FormSelect>
          <Button className="btn-icon" variant="light" title="Actualizar" onClick={() => void load()}><LuRefreshCw /></Button>
          <Button className="raw-material-create" onClick={openNew}><LuPlus />Nueva materia prima</Button>
        </div>
      </CardHeader>
      <CardBody className="raw-material-body">
        {loading && <div className="raw-material-state"><Spinner size="sm" /><span>Cargando materias primas...</span></div>}
        {!loading && filtered.length > 0 && <div className="raw-material-grid">{filtered.map(material =>
          <article className={`raw-material-card ${material.type === "Gem" ? "is-gem" : "is-metal"}`} key={`${material.type}-${material.id}`} role="button" tabIndex={0} onClick={() => setSelectedMaterial(material)} onKeyDown={event => { if (event.key === "Enter") setSelectedMaterial(material); }}>
            <div className="raw-material-card-top"><div className="raw-material-icon"><LuGem /></div><div className="raw-material-title"><div className="d-flex align-items-center gap-2"><h5>{material.name}</h5><Badge bg={material.type === "Gem" ? "info-subtle" : "warning-subtle"} text={material.type === "Gem" ? "info" : "warning"}>{material.type === "Gem" ? "Gema" : "Metal"}</Badge></div><span>{material.description || `Ítem #${material.itemId}`}</span></div><div className="raw-material-stock"><strong>{material.totalStock}</strong><small>en stock</small></div></div>
            <div className="raw-material-specs"><div><span>Clasificación</span><strong>{material.classification}</strong></div><div><span>Color</span><strong>{material.color}</strong></div><div><span>{material.type === "Gem" ? "Claridad y corte" : "Pureza"}</span><strong>{material.quality}</strong></div></div>
            <div className="raw-material-vaults"><span className="raw-material-vault-label">Existencias por bóveda y variante</span>{material.stocks.length ? <div className="raw-material-variant-list">{material.stocks.map(stock =>
              <div className="raw-material-variant" key={stock.itemStockId}>
                <div className="raw-material-variant-heading"><strong>{stock.vaultName}</strong><b>{stock.quantity} {stock.quantity === 1 ? "unidad" : "unidades"}</b></div>
                <span>{stockDimensions(stock)}</span>
                <span>Quilates: {stockNumber.format(stock.carat)} ct</span>
              </div>)}</div> : <span className="raw-material-empty-stock">Sin existencias en bóvedas</span>}</div>
          </article>)}</div>}
        {!loading && !filtered.length && <div className="raw-material-state empty"><div className="raw-material-icon"><LuGem /></div><strong>No encontramos materias primas</strong><span>Prueba con otro término o registra una nueva.</span></div>}
      </CardBody>
    </Card>

    <Modal show={selectedMaterial !== null} onHide={() => setSelectedMaterial(null)} centered size="lg" className="raw-material-detail-modal">
      {selectedMaterial && <>
        <Modal.Header closeButton>
          <div className="raw-material-detail-heading">
            <span className={`raw-material-detail-icon ${selectedMaterial.type === "Gem" ? "is-gem" : "is-metal"}`}><LuGem /></span>
            <div><span className="raw-material-eyebrow">Detalle de materia prima</span><Modal.Title>{selectedMaterial.name}</Modal.Title></div>
          </div>
        </Modal.Header>
        <Modal.Body>
          <div className="raw-material-detail-summary">
            <div><span>Tipo</span><strong>{selectedMaterial.type === "Gem" ? "Gema" : "Metal"}</strong></div>
            <div><span>Stock total</span><strong>{selectedMaterial.totalStock} unidades</strong></div>
            <div><span>Estado</span><strong className={selectedMaterial.isActive ? "is-active" : "is-inactive"}>{selectedMaterial.isActive ? "Activo" : "Inactivo"}</strong></div>
            <div><span>Código interno</span><strong>Ítem #{selectedMaterial.itemId}</strong></div>
          </div>
          {selectedMaterial.description && <div className="raw-material-detail-description"><span>Descripción</span><p>{selectedMaterial.description}</p></div>}
          <div className="raw-material-detail-specs">
            <div><span>Clasificación</span><strong>{selectedMaterial.classification}</strong></div>
            <div><span>Color</span><strong>{selectedMaterial.color}</strong></div>
            <div><span>{selectedMaterial.type === "Gem" ? "Claridad y corte" : "Pureza"}</span><strong>{selectedMaterial.quality}</strong></div>
          </div>
          <section className="raw-material-detail-vaults">
            <div className="raw-material-detail-section-title"><div><span>Distribución de existencias</span><p>Detalle por bóveda, medidas y quilates</p></div><Badge bg="light" text="dark">{new Set(selectedMaterial.stocks.map(stock => stock.vaultId)).size} bóveda(s) · {selectedMaterial.stocks.length} variante(s)</Badge></div>
            {selectedMaterial.stocks.length > 0 ? <div className="raw-material-detail-vault-list">{selectedMaterial.stocks.map(stock => <div key={stock.itemStockId}><span className="vault-marker">◆</span><div><strong>{stock.vaultName}</strong><small>{stockDimensions(stock)}</small><small>Quilates: {stockNumber.format(stock.carat)} ct</small></div><b>{stock.quantity}<small className="d-block">unidades</small></b></div>)}</div> : <div className="raw-material-detail-no-stock">Esta materia prima todavía no tiene existencias registradas en bóvedas.</div>}
          </section>
        </Modal.Body>
        <Modal.Footer><Button variant="secondary" onClick={() => setSelectedMaterial(null)}>Cerrar</Button></Modal.Footer>
      </>}
    </Modal>
    <Modal show={show} onHide={() => !saving && setShow(false)} centered size="lg"><Form onSubmit={save}><Modal.Header closeButton><Modal.Title>Nueva materia prima</Modal.Title></Modal.Header><Modal.Body>{formError && <Alert variant="danger">{formError}</Alert>}<Row className="g-3">
      <Col md={4}><Form.Label>Tipo</Form.Label><FormSelect value={form.type} onChange={event => setForm(current => ({ ...current, type: event.target.value as "Gem" | "Metal" }))}><option value="Gem">Gema</option><option value="Metal">Metal</option></FormSelect></Col>
      <Col md={8}><Form.Label>Nombre generado</Form.Label><Form.Control readOnly value={generatedName} aria-describedby="generated-name-help" /><Form.Text id="generated-name-help">Se actualiza según la clasificación seleccionada.</Form.Text></Col>
      <Col md={12}><Form.Label>Descripción</Form.Label><Form.Control as="textarea" rows={2} maxLength={500} value={form.description} onChange={event => setForm(current => ({ ...current, description: event.target.value }))} /></Col>
      <Col md={6}><Form.Label>Color</Form.Label><FormSelect required value={form.colorId} onChange={event => setForm(current => ({ ...current, colorId: Number(event.target.value) }))}>{catalogs.colors.map(value => <option key={value.id} value={value.id}>{value.name} ({value.code})</option>)}</FormSelect></Col>
      {form.type === "Gem" ? <><Col md={6}><Form.Label>Subcategoría</Form.Label><FormSelect required value={form.gemSubcategoryId} onChange={event => setForm(current => ({ ...current, gemSubcategoryId: Number(event.target.value) }))}>{catalogs.gemSubcategories.map(value => <option key={value.id} value={value.id}>{value.name}</option>)}</FormSelect></Col><Col md={6}><Form.Label>Claridad</Form.Label><FormSelect required value={form.clarityId} onChange={event => setForm(current => ({ ...current, clarityId: Number(event.target.value) }))}>{catalogs.clarities.map(value => <option key={value.id} value={value.id}>{value.name}</option>)}</FormSelect></Col><Col md={6}><Form.Label>Corte</Form.Label><FormSelect required value={form.cutId} onChange={event => setForm(current => ({ ...current, cutId: Number(event.target.value) }))}>{catalogs.cuts.map(value => <option key={value.id} value={value.id}>{value.name}</option>)}</FormSelect></Col></> : <><Col md={6}><Form.Label>Subcategoría</Form.Label><FormSelect required value={form.metalSubcategoryId} onChange={event => { const id=Number(event.target.value); const purity=catalogs.purities.find(value => value.metalSubcategoryId === id); setForm(current => ({ ...current, metalSubcategoryId:id, purityId:purity?.id ?? 0 })); }}>{catalogs.metalSubcategories.map(value => <option key={value.id} value={value.id}>{value.name}</option>)}</FormSelect></Col><Col md={6}><Form.Label>Pureza</Form.Label><FormSelect required value={form.purityId} onChange={event => setForm(current => ({ ...current, purityId:Number(event.target.value) }))}>{catalogs.purities.filter(value => value.metalSubcategoryId === form.metalSubcategoryId).map(value => <option key={value.id} value={value.id}>{value.name}</option>)}</FormSelect></Col></>}
    </Row></Modal.Body><Modal.Footer><Button variant="secondary" onClick={() => setShow(false)} disabled={saving}>Cancelar</Button><Button type="submit" disabled={saving}>{saving ? "Guardando..." : "Registrar"}</Button></Modal.Footer></Form></Modal>
  </Container>;
};
export default RawMaterials;
