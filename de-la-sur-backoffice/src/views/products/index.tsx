import { type FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import { Badge, Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Row, Table } from "react-bootstrap";
import { LuBoxes, LuPlus } from "react-icons/lu";
import { TbEdit, TbTrash } from "react-icons/tb";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import { productManagementApi } from "@/helpers/api/product-management.api";
import { referenceDataApi } from "@/helpers/api/reference-data.api";
import { slotTypesApi } from "@/helpers/api/slot-types.api";
import type {
  GemConfiguration, ManagedProduct, ManagedProductInput, ProductMaterialInput,
  ProductImage, RecipeMaterial, WeightUnit,
} from "@/types/product-management";
import { FormSelect } from "@/components/wrappers/Select";
import type { ProductType, SlotType } from "@/types/slot-type";
import type { ReferenceData } from "@/types/reference-data";

const emptyProduct: ManagedProductInput = {
  name: "", sku: "", productTypeId: 0, collection: null, subtype: "Solitario",
  gemConfiguration: "None", description: null, isActive: true, materials: [],
};

const configurationOptions: { value: GemConfiguration; label: string; description: string; symbol: string }[] = [
  { value: "None", label: "Sin gemas", description: "Únicamente metal estructural", symbol: "○" },
  { value: "Center", label: "Gema central", description: "Una protagonista al centro", symbol: "◆" },
  { value: "CenterAndSides", label: "Gemas laterales", description: "Gema central y laterales", symbol: "◆◆◆" },
  { value: "Custom", label: "Personalizada", description: "Agrega espacios libremente", symbol: "✦" },
];

const Products = () => {
  const [products, setProducts] = useState<ManagedProduct[]>([]);
  const [availableMaterials, setAvailableMaterials] = useState<RecipeMaterial[]>([]);
  const [slotTypes, setSlotTypes] = useState<SlotType[]>([]);
  const [productTypes, setProductTypes] = useState<ProductType[]>([]);
  const [references, setReferences] = useState<ReferenceData | null>(null);
  const [editingImages, setEditingImages] = useState<ProductImage[]>([]);
  const [newImages, setNewImages] = useState<File[]>([]);
  const [deletedImageIds, setDeletedImageIds] = useState<number[]>([]);
  const [form, setForm] = useState<ManagedProductInput>(emptyProduct);
  const [lateralCount, setLateralCount] = useState(4);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [show, setShow] = useState(false);
  const [error, setError] = useState("");
  const [formError, setFormError] = useState("");
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("all");
  const [typeFilter, setTypeFilter] = useState("all");
  const selectedProductTypeName = productTypes.find(type => type.id === form.productTypeId)?.name ?? "";
  const selectedMaterialNames = [...new Set(form.materials
    .map(line => availableMaterials.find(material => material.itemId === line.itemId)?.name)
    .filter((name): name is string => Boolean(name)))];
  const generatedProductName = [selectedProductTypeName, ...selectedMaterialNames]
    .filter(Boolean)
    .join(" - ");
  const filteredProducts = useMemo(() => { const term = search.trim().toLocaleLowerCase("es"); return products.filter(product => (!term || [product.name, product.sku, product.collection, product.productTypeName].some(value => String(value ?? "").toLocaleLowerCase("es").includes(term))) && (statusFilter === "all" || String(product.isActive) === statusFilter) && (typeFilter === "all" || String(product.productTypeId) === typeFilter)); }, [products, search, statusFilter, typeFilter]);

  const load = useCallback(async () => {
    const [productResponse, materialResponse, slotResponse, typeResponse, referenceResponse] = await Promise.all([
      productManagementApi.get(), productManagementApi.getMaterials(),
      slotTypesApi.get(), slotTypesApi.getProductTypes(), referenceDataApi.get(),
    ]);
    setProducts(productResponse.data);
    setAvailableMaterials(materialResponse.data);
    setSlotTypes(slotResponse.data);
    setProductTypes(typeResponse.data);
    setReferences(referenceResponse.data);
  }, []);

  useEffect(() => {
    // La carga inicial sincroniza el componente con cinco recursos remotos.
    // eslint-disable-next-line react-hooks/set-state-in-effect
    void load();
  }, [load]);

  const slotByCode = (code: string, materialType: "Gem" | "Metal") =>
    slotTypes.find(slot => slot.code === code && slot.isActive)
    ?? slotTypes.find(slot => slot.materialType === materialType && slot.isActive);

  const createSlot = (
    code: string, slotName: string, position: string | null, quantity: number,
  ): ProductMaterialInput | null => {
    const materialType = code === "METAL" ? "Metal" : "Gem";
    const slot = slotByCode(code, materialType);
    if (!slot) return null;
    return {
      itemId: 0, quantity, slotTypeId: slot.id, slotName,
      estimatedWeight: materialType === "Metal" ? 4.5 : 0.1,
      weightUnit: materialType === "Metal" ? "Gram" : "Carat",
      wastePercentage: materialType === "Metal" ? 5 : 0,
      isRequired: true, position,
      shape: materialType === "Gem" ? "Redonda" : null,
      length: materialType === "Gem" ? 5.2 : null,
      width: materialType === "Gem" ? 5.2 : null,
    };
  };

  const generateSlots = (configuration: GemConfiguration, count = lateralCount) => {
    const generated: ProductMaterialInput[] = [];
    const metal = createSlot("METAL", "Metal principal", "Estructura", 1);
    if (metal) generated.push(metal);
    if (configuration === "Center" || configuration === "CenterAndSides") {
      const center = createSlot("CENTER_GEM", "Gema central", "Centro", 1);
      if (center) generated.push({ ...center, estimatedWeight: 0.5 });
    }
    if (configuration === "Sides" || configuration === "CenterAndSides") {
      const sideCode = slotTypes.some(slot => slot.code === "SIDE_GEMS") ? "SIDE_GEMS" : "GEMS";
      const sides = createSlot(sideCode, "Gemas laterales", "Lateral", count);
      if (sides) generated.push(sides);
    }
    setForm(current => ({ ...current, gemConfiguration: configuration, materials: generated }));
  };

  const openNew = () => {
    const ring = productTypes.find(type => type.code === "ANILLO" && type.isActive)
      ?? productTypes.find(type => type.isActive);
    setEditingId(null);
    setEditingImages([]);
    setNewImages([]);
    setDeletedImageIds([]);
    setLateralCount(4);
    setForm({ ...emptyProduct, productTypeId: ring?.id ?? 0 });
    setFormError("");
    setShow(true);
    setTimeout(() => generateSlots("None"), 0);
  };

  const openEdit = (product: ManagedProduct) => {
    setEditingId(product.id);
    setEditingImages(product.images);
    setNewImages([]);
    setDeletedImageIds([]);
    setForm({
      name: product.name, sku: product.sku, productTypeId: product.productTypeId,
      collection: product.collection, subtype: product.subtype,
      gemConfiguration: product.gemConfiguration, description: product.description,
      isActive: product.isActive,
      materials: product.materials.map(({ name: _name, slotTypeName: _slotTypeName, ...material }) => material),
    });
    setLateralCount(product.materials
      .filter(material => material.position?.toLowerCase().includes("lateral"))
      .reduce((sum, material) => sum + material.quantity, 0) || 4);
    setFormError("");
    setShow(true);
  };

  const updateMaterial = <K extends keyof ProductMaterialInput>(
    index: number, key: K, value: ProductMaterialInput[K],
  ) => setForm(current => ({
    ...current,
    materials: current.materials.map((line, lineIndex) =>
      lineIndex === index ? { ...line, [key]: value } : line),
  }));

  const save = async (event: FormEvent) => {
    event.preventDefault();
    if (!generatedProductName || !form.sku.trim() || form.productTypeId <= 0) {
      setFormError("Nombre, SKU y tipo de producto son obligatorios.");
      return;
    }
    if (!form.materials.length || !form.materials.some(line =>
      slotTypes.find(slot => slot.id === line.slotTypeId)?.materialType === "Metal")) {
      setFormError("La receta debe incluir el metal principal.");
      return;
    }
    if (form.materials.some(line => line.itemId <= 0 || line.quantity <= 0
      || line.estimatedWeight <= 0 || !line.slotName.trim()
      || line.wastePercentage < 0 || line.wastePercentage > 100)) {
      setFormError("Completa correctamente cada espacio de la receta.");
      return;
    }
    if (form.materials.some(line => {
      const rawMaterial = availableMaterials.find(material => material.itemId === line.itemId);
      const slot = slotTypes.find(type => type.id === line.slotTypeId);
      return !rawMaterial || !slot || rawMaterial.type !== slot.materialType
        || (rawMaterial.type === "Metal" && line.weightUnit !== "Gram")
        || (rawMaterial.type === "Gem" && line.weightUnit !== "Carat");
    })) {
      setFormError("Cada espacio debe usar una materia prima y unidad compatibles.");
      return;
    }
    try {
      const productInput = { ...form, name: generatedProductName };
      if (editingId) await productManagementApi.updateWithImages(editingId, productInput, newImages, deletedImageIds);
      else await productManagementApi.createWithImages(productInput, newImages);
      setShow(false);
      await load();
    } catch {
      setFormError("No se pudo guardar. Verifica que nombre y SKU no estén registrados.");
    }
  };

  const remove = async (product: ManagedProduct) => {
    if (!confirm(`¿Desactivar “${product.name}”?`)) return;
    try { await productManagementApi.delete(product.id); await load(); }
    catch { setError("No se pudo desactivar el producto."); }
  };

  const addCustomSlot = () => {
    const slot = slotTypes.find(value => value.isActive);
    if (!slot) return;
    setForm(current => ({
      ...current,
      materials: [...current.materials, {
        itemId: 0, quantity: 1, slotTypeId: slot.id, slotName: slot.name,
        estimatedWeight: 1, weightUnit: slot.materialType === "Metal" ? "Gram" : "Carat",
        wastePercentage: 0, isRequired: true, position: null, shape: null,
        length: null, width: null,
      }],
    }));
  };

  const modalProductTypeName = selectedProductTypeName.toLocaleLowerCase("es") || "producto";
  const apiUrl = import.meta.env.VITE_API_URL || "http://localhost:5000";

  const stageImageDeletion = (imageId: number) => {
    setEditingImages(current => current.filter(image => image.id !== imageId));
    setDeletedImageIds(current => [...current, imageId]);
  };

  return <Container fluid>
    <PageBreadcrumb title="Productos" />
    <Row className="g-3 mb-4">
      <Col md={6}><Card><CardBody><div className="text-muted">Productos registrados</div><div className="fs-2 fw-bold">{products.length}</div></CardBody></Card></Col>
      <Col md={6}><Card><CardBody><div className="text-muted">Unidades disponibles</div><div className="fs-2 fw-bold">{products.reduce((sum, product) => sum + product.availableQuantity, 0)}</div></CardBody></Card></Col>
    </Row>
    {error && <div className="alert alert-danger">{error}</div>}
    <Card>
      <CardHeader className="d-flex justify-content-between align-items-center">
        <div><h4 className="mb-1">Catálogo de productos</h4><span className="text-muted">Productos terminados y composición por espacios.</span></div>
        <Button onClick={openNew}><LuPlus className="me-1" />Nuevo producto</Button>
      </CardHeader>
      <CardHeader className="border-top"><Row className="g-2"><Col lg={5}><Form.Control type="search" placeholder="Buscar por producto, SKU o colección" value={search} onChange={event => setSearch(event.target.value)} /></Col><Col lg={4}><FormSelect aria-label="Filtrar por tipo de producto" value={typeFilter} onChange={event => setTypeFilter(event.target.value)}><option value="all">Todos los tipos</option>{productTypes.map(type => <option key={type.id} value={type.id}>{type.name}</option>)}</FormSelect></Col><Col lg={3}><FormSelect aria-label="Filtrar por estado" value={statusFilter} onChange={event => setStatusFilter(event.target.value)}><option value="all">Todos los estados</option><option value="true">Activos</option><option value="false">Inactivos</option></FormSelect></Col></Row></CardHeader>
      <Table responsive hover className="mb-0 align-middle">
        <thead><tr><th>Producto</th><th>Receta</th><th>Estado</th><th className="text-end">Stock</th><th className="text-end">Acciones</th></tr></thead>
        <tbody>{filteredProducts.map(product => <tr key={product.id}>
          <td><div className="d-flex gap-2 align-items-center">{product.images[0] ? <img src={`${apiUrl}${product.images[0].path}`} alt="" width={48} height={48} className="rounded object-fit-cover" /> : <LuBoxes className="text-primary fs-4" />}<div><div className="fw-semibold">{product.name}</div><small className="text-muted">{product.sku} · {product.productTypeName}{product.collection ? ` · ${product.collection}` : ""}</small></div></div></td>
          <td>{product.materials.map(material => `${material.slotName}: ${material.name} × ${material.quantity}`).join(", ")}</td>
          <td><Badge bg={product.isActive ? "success-subtle" : "secondary-subtle"} text={product.isActive ? "success" : "secondary"}>{product.isActive ? "Activo" : "Inactivo"}</Badge></td>
          <td className="text-end fw-semibold">{product.availableQuantity}</td>
          <td className="text-end"><Button variant="light" size="sm" onClick={() => openEdit(product)}><TbEdit /></Button>{" "}<Button variant="light" size="sm" onClick={() => void remove(product)}><TbTrash /></Button></td>
        </tr>)}{!filteredProducts.length && <tr><td colSpan={5} className="text-center text-muted py-5">No hay productos que coincidan con los filtros.</td></tr>}</tbody>
      </Table>
    </Card>

    <Modal show={show} onHide={() => setShow(false)} size="xl" scrollable centered
      className="product-editor-modal" dialogClassName="product-editor-dialog"
      contentClassName="product-editor-content">
      <Form onSubmit={save}>
        <Modal.Header closeButton className="product-editor-header"><div>
          <div className="product-editor-eyebrow">Diseño de producto</div>
          <Modal.Title>{editingId ? `Editar ${modalProductTypeName}` : `Crear ${modalProductTypeName}`}</Modal.Title>
          <div className="product-editor-steps"><span>1 Información</span><span>2 Gemas</span><span>3 Composición</span></div>
        </div></Modal.Header>
        <Modal.Body className="product-editor-body">
          {formError && <div className="alert alert-danger">{formError}</div>}
          <Card className="product-section-card mb-3"><CardHeader><div className="section-number">1</div><div><h5 className="mb-0">Información general</h5><small>Identifica y clasifica la pieza</small></div></CardHeader><CardBody>
            <Row className="g-3">
              <Col md={4}><Form.Label>Tipo de producto</Form.Label><FormSelect required value={form.productTypeId} onChange={event => { const productTypeId = Number(event.target.value); setForm(current => ({ ...current, productTypeId })); }}>{productTypes.filter(type => type.isActive || type.id === form.productTypeId).map(type => <option key={type.id} value={type.id}>{type.name}</option>)}</FormSelect></Col>
              <Col md={4}><Form.Label>Nombre</Form.Label><Form.Control required disabled maxLength={100} value={generatedProductName} /></Col>
              <Col md={4}><Form.Label>Código / SKU</Form.Label><Form.Control required maxLength={50} value={form.sku} onChange={event => setForm(current => ({ ...current, sku: event.target.value.toUpperCase() }))} /></Col>
              <Col md={4}><Form.Label>Colección</Form.Label><FormSelect value={form.collection ?? ""} onChange={event => setForm(current => ({ ...current, collection: event.target.value || null }))}><option value="">Sin colección</option>{references?.productCollections.map(option => <option key={option.code} value={option.code}>{option.name}</option>)}</FormSelect></Col>
              <Col md={4}><Form.Label>Subtipo</Form.Label><FormSelect value={form.subtype ?? ""} onChange={event => setForm(current => ({ ...current, subtype: event.target.value || null }))}><option value="">Sin subtipo</option>{references?.productSubtypes.filter(option => option.productTypeId === form.productTypeId).map(option => <option key={option.code} value={option.code}>{option.name}</option>)}</FormSelect></Col>
              <Col md={12}><Form.Label>Descripción</Form.Label><Form.Control as="textarea" rows={2} maxLength={500} value={form.description ?? ""} onChange={event => setForm(current => ({ ...current, description: event.target.value || null }))} /></Col>
            </Row>
          </CardBody></Card>

          <Card className="product-section-card mb-3"><CardHeader><div className="section-number">2</div><div><h5 className="mb-0">Configuración de gemas</h5><small>Elige una base y generaremos sus espacios</small></div></CardHeader><CardBody>
            <div className="configuration-grid">{configurationOptions.map(option => <label key={option.value} className={`configuration-option ${form.gemConfiguration === option.value ? "selected" : ""}`}>
              <input type="radio" name="gemConfiguration" checked={form.gemConfiguration === option.value} onChange={() => generateSlots(option.value)} />
              <span className="configuration-symbol">{option.symbol}</span>
              <span><strong>{option.label}</strong><small>{option.description}</small></span>
              <span className="configuration-check">✓</span>
            </label>)}</div>
            {(form.gemConfiguration === "Sides" || form.gemConfiguration === "CenterAndSides") && <Row className="g-3 mt-2">
              <Col md={4}><Form.Label>Número de gemas laterales</Form.Label><Form.Control type="number" min={1} value={lateralCount} onChange={event => { const count = Math.max(1, Number(event.target.value)); setLateralCount(count); generateSlots(form.gemConfiguration, count); }} /></Col>

            </Row>}
          </CardBody></Card>

          <Card className="product-section-card"><CardHeader className="d-flex justify-content-between align-items-center"><div className="d-flex align-items-center gap-3"><div className="section-number">3</div><div><h5 className="mb-0">Composición y espacios</h5><small>{form.materials.length} espacios en la receta</small></div></div><Button type="button" size="sm" variant="outline-primary" onClick={addCustomSlot}><LuPlus /> Agregar espacio</Button></CardHeader><CardBody>
            {form.materials.map((line, index) => {
              const selectedSlot = slotTypes.find(slot => slot.id === line.slotTypeId);
              const isGem = selectedSlot?.materialType === "Gem";
              return <Card className={`recipe-slot-card mb-3 ${isGem ? "gem-slot" : "metal-slot"}`} key={index}><CardBody>
                <div className="d-flex justify-content-between align-items-center mb-2"><div><Badge bg={isGem ? "info-subtle" : "warning-subtle"} text={isGem ? "info" : "warning"}>{isGem ? "Gema" : "Metal"}</Badge><h6 className="d-inline ms-2">{line.slotName || `Espacio ${index + 1}`}</h6></div><Button type="button" size="sm" variant="light" className="text-danger" onClick={() => setForm(current => ({ ...current, materials: current.materials.filter((_, i) => i !== index) }))}><TbTrash /></Button></div>
                <Row className="g-2">
                  <Col md={3}><Form.Label>Nombre del espacio</Form.Label><Form.Control required value={line.slotName} onChange={event => updateMaterial(index, "slotName", event.target.value)} /></Col>
                  <Col md={3}><Form.Label>Tipo de espacio</Form.Label><FormSelect value={line.slotTypeId} onChange={event => { const id = Number(event.target.value); const slot = slotTypes.find(value => value.id === id); updateMaterial(index, "slotTypeId", id); if (slot) updateMaterial(index, "weightUnit", slot.materialType === "Metal" ? "Gram" : "Carat"); }}>{slotTypes.filter(slot => slot.isActive || slot.id === line.slotTypeId).map(slot => <option key={slot.id} value={slot.id}>{slot.name}</option>)}</FormSelect></Col>
                  <Col md={3}><Form.Label>Materia prima</Form.Label><FormSelect required value={line.itemId} onChange={event => updateMaterial(index, "itemId", Number(event.target.value))}><option value={0}>Seleccionar</option>{availableMaterials.filter(material => material.type === selectedSlot?.materialType).map(material => <option key={material.itemId} value={material.itemId}>{material.name}</option>)}</FormSelect></Col>
                  <Col md={1}><Form.Label>Cantidad</Form.Label><Form.Control required type="number" min={1} value={line.quantity} onChange={event => updateMaterial(index, "quantity", Number(event.target.value))} /></Col>
                  <Col md={2}><Form.Label>Posición</Form.Label><FormSelect value={line.position ?? ""} onChange={event => updateMaterial(index, "position", event.target.value || null)}><option value="">Sin posición</option>{references?.materialPositions.map(option => <option key={option.code} value={option.code}>{option.name}</option>)}</FormSelect></Col>
                  <Col md={2}><Form.Label>Peso estimado</Form.Label><Form.Control required type="number" min={0.001} step={0.001} value={line.estimatedWeight} onChange={event => updateMaterial(index, "estimatedWeight", Number(event.target.value))} /></Col>
                  <Col md={2}><Form.Label>Unidad</Form.Label><FormSelect value={line.weightUnit} onChange={event => updateMaterial(index, "weightUnit", event.target.value as WeightUnit)} disabled>{references?.weightUnits.map(option => <option key={option.code} value={option.code}>{option.name}</option>)}</FormSelect></Col>
                  <Col md={2}><Form.Label>Merma %</Form.Label><Form.Control type="number" min={0} max={100} step={0.01} value={line.wastePercentage} onChange={event => updateMaterial(index, "wastePercentage", Number(event.target.value))} /></Col>
                  {isGem && <><Col md={2}><Form.Label>Forma</Form.Label><FormSelect value={line.shape ?? ""} onChange={event => updateMaterial(index, "shape", event.target.value || null)}><option value="">Sin forma</option>{references?.materialShapes.map(option => <option key={option.code} value={option.code}>{option.name}</option>)}</FormSelect></Col><Col md={2}><Form.Label>Largo (mm)</Form.Label><Form.Control type="number" min={0.01} step={0.01} value={line.length ?? ""} onChange={event => updateMaterial(index, "length", event.target.value ? Number(event.target.value) : null)} /></Col><Col md={2}><Form.Label>Ancho (mm)</Form.Label><Form.Control type="number" min={0.01} step={0.01} value={line.width ?? ""} onChange={event => updateMaterial(index, "width", event.target.value ? Number(event.target.value) : null)} /></Col></>}
                  <Col md={2} className="d-flex align-items-end pb-2"><Form.Check type="switch" label="Obligatorio" checked={line.isRequired} onChange={event => updateMaterial(index, "isRequired", event.target.checked)} /></Col>
                </Row>
              </CardBody></Card>;
            })}
          </CardBody></Card>
          <Card className="product-section-card mt-3"><CardHeader><div className="section-number">4</div><div><h5 className="mb-0">Imágenes</h5><small>Hasta 6 imágenes por producto; la primera es la principal</small></div></CardHeader><CardBody>
            <Form.Control type="file" multiple accept="image/jpeg,image/png,image/webp" disabled={editingImages.length + newImages.length >= 6} onChange={event => { const input = event.target as HTMLInputElement; const files = [...(input.files ?? [])]; setNewImages(current => [...current, ...files].slice(0, 6 - editingImages.length)); input.value = ""; }} />
            <div className="d-flex flex-wrap gap-2 mt-3">{newImages.map((image, index) => <Badge key={`${image.name}-${image.lastModified}`} bg="light" text="dark" className="p-2">{!editingId && index === 0 ? "Principal · " : ""}{image.name} <button type="button" className="btn-close ms-2" aria-label={`Quitar ${image.name}`} onClick={() => setNewImages(current => current.filter((_, itemIndex) => itemIndex !== index))} /></Badge>)}</div>
            {editingId ? <>
              <div className="d-flex flex-wrap gap-3 mt-3">{editingImages.map(image => <div key={image.id} className="position-relative">
                <img src={`${apiUrl}${image.path}`} alt={image.fileName} width={120} height={120} className="rounded object-fit-cover border" />
                {image.isPrimary ? <Badge bg="primary" className="position-absolute top-0 start-0 m-1">Principal</Badge> : null}
                <Button type="button" variant="danger" size="sm" className="position-absolute bottom-0 end-0 m-1" aria-label={`Eliminar ${image.fileName}`} onClick={() => stageImageDeletion(image.id)}><TbTrash /></Button>
              </div>)}</div>
            </> : null}
          </CardBody></Card>
          {editingId && <Form.Check className="mt-3" type="switch" label="Producto activo" checked={form.isActive} onChange={event => setForm(current => ({ ...current, isActive: event.target.checked }))} />}
        </Modal.Body>
        <Modal.Footer className="product-editor-footer"><div className="me-auto"><strong>{form.materials.length}</strong> espacios configurados</div><Button variant="light" onClick={() => setShow(false)}>Cancelar</Button><Button type="submit" className="px-4">Guardar producto</Button></Modal.Footer>
      </Form>
    </Modal>
  </Container>;
};

export default Products;
