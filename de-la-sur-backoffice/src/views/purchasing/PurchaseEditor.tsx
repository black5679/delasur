import { duplicatePurchaseVariants, purchaseVariantKey } from "@/helpers/purchase-variant";
import { type FormEvent, useEffect, useMemo, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { Button, Card, CardBody, CardFooter, CardHeader, Col, Container, Form, InputGroup, Row } from "react-bootstrap";
import { LuArrowLeft, LuPlus } from "react-icons/lu";
import { TbTrash } from "react-icons/tb";

import PageBreadcrumb from "@/components/PageBreadcrumb";
import Select, { FormSelect } from "@/components/wrappers/Select";
import usePurchasing from "@/hooks/usePurchasing";
import useRawMaterial from "@/hooks/useRawMaterial";
import type { PurchaseItemRequest, PurchaseStatus } from "@/types/purchasing";
import type { PurchaseInput } from "@/types/purchasing";
import { suppliersApi } from "@/helpers/api/suppliers.api";
import { purchasingApi } from "@/helpers/api/purchasing.api";
import type { Supplier } from "@/types/supplier";
import { referenceDataApi } from "@/helpers/api/reference-data.api";
import type { ReferenceData } from "@/types/reference-data";

type GemOption = {
  value: number;
  label: string;
};

const emptyItem: PurchaseItemRequest = {
  itemId: 0,
  name: "",
  length: 0,
  width: 0,
  height: 0,
  carat: 0,
  quantity: 0,
  price: 0,
  measurementUnitId: 1,
};

const formatCurrency = (value: number) => new Intl.NumberFormat("es-PE", {
  style: "currency",
  currency: "PEN",
  maximumFractionDigits: 2,
}).format(value);

const toDateInputValue = (value: string | null | undefined) => value?.slice(0, 10) ?? "";

const PurchaseEditor = () => {
  const { purchaseId: purchaseIdParam } = useParams();
  const navigate = useNavigate();
  const purchaseId = Number.parseInt(purchaseIdParam ?? "", 10);
  const isEditing = Number.isInteger(purchaseId) && purchaseId > 0;
  const { errorMessage: requestError, getPurchaseById, createPurchase, updatePurchase } = usePurchasing();
  const { getGems, gems } = useRawMaterial();
  const [items, setItems] = useState<PurchaseItemRequest[]>([{ ...emptyItem }]);
  const [suppliers, setSuppliers] = useState<Supplier[]>([]);
  const [purchaseStatuses, setPurchaseStatuses] = useState<PurchaseStatus[]>([]);
  const [references, setReferences] = useState<ReferenceData | null>(null);
  const [header, setHeader] = useState<Omit<PurchaseInput, "items">>({ supplierId: 0, purchaseDate: new Date().toISOString().slice(0, 10), documentType: "Factura", documentNumber: "", currency: "PEN", exchangeRate: 1, paymentTerm: "Cash", dueDate: null, expectedDeliveryDate: null, status: "Pending", notes: null, discount: 0, tax: 0, otherCosts: 0 });
  const [errorMessage, setErrorMessage] = useState("");
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [isLoadingPurchase, setIsLoadingPurchase] = useState(isEditing);
  const [wasValidated, setWasValidated] = useState(false);

  useEffect(() => {
    void getGems();
    void suppliersApi.get()
      .then(response => setSuppliers(response.data))
      .catch(() => setErrorMessage("No se pudieron cargar los proveedores."));
    void purchasingApi.getStatuses()
      .then(response => setPurchaseStatuses(response.data))
      .catch(() => setErrorMessage("No se pudieron cargar los estados de compra."));
    void referenceDataApi.get()
      .then(response => setReferences(response.data))
      .catch(() => setErrorMessage("No se pudieron cargar los catálogos comerciales."));
  }, [getGems]);

  useEffect(() => {
    if (!purchaseIdParam) return;

    if (!isEditing) {
      navigate("/purchasing", { replace: true });
      return;
    }

    const loadPurchase = async () => {
      setIsLoadingPurchase(true);
      const purchase = await getPurchaseById(purchaseId);
      if (!purchase) {
        navigate("/purchasing", { replace: true });
        return;
      }

      setItems(purchase.items.map((item) => ({
        itemId: item.itemId,
        name: item.name,
        length: item.length,
        width: item.width,
        height: item.height,
        carat: item.carat,
        quantity: item.quantity,
        price: item.price,
        measurementUnitId: item.measurementUnitId ?? 1,
      })));
      const purchaseDate = toDateInputValue(purchase.purchaseDate);
      setHeader({ supplierId: purchase.supplierId, purchaseDate, documentType: purchase.documentType, documentNumber: purchase.documentNumber, currency: purchase.currency, exchangeRate: purchase.exchangeRate, paymentTerm: purchase.paymentTerm, dueDate: toDateInputValue(purchase.dueDate) || null, expectedDeliveryDate: toDateInputValue(purchase.expectedDeliveryDate) || null, status: purchase.status, notes: purchase.notes, discount: purchase.discount, tax: purchase.tax, otherCosts: purchase.otherCosts });
      setIsLoadingPurchase(false);
    };

    void loadPurchase();
  }, [getPurchaseById, isEditing, navigate, purchaseId, purchaseIdParam]);

  const subtotal = useMemo(() => items.reduce((sum, item) => sum + item.quantity * item.price, 0), [items]);
  const total = subtotal - header.discount + header.tax + header.otherCosts;
  const gemOptions = useMemo<GemOption[]>(() => gems.map((gem) => ({ value: gem.id, label: gem.name })), [gems]);
  const selectableStatuses = useMemo(() =>
    purchaseStatuses.filter(status => status.code !== "Received" || header.status === "Received"),
  [header.status, purchaseStatuses]);
  const duplicatedVariants = useMemo(() => duplicatePurchaseVariants(items), [items]);

  const handleItemChange = (index: number, field: keyof PurchaseItemRequest, value: string | number) => {
    setItems((current) => current.map((item, itemIndex) => {
      if (itemIndex !== index) return item;

      if (field === "itemId") {
        const selectedGem = gems.find((gem) => gem.id === Number(value));
        return selectedGem
          ? { ...item, itemId: selectedGem.itemId, name: selectedGem.name }
          : { ...item, itemId: 0, name: "" };
      }

      return { ...item, [field]: Number(value || 0) };
    }));
  };

  const addItem = () => {
    setItems((current) => [...current, { ...emptyItem }]);
    setErrorMessage("");
  };
  const removeItem = (index: number) => setItems((current) => current.filter((_, itemIndex) => itemIndex !== index));

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setWasValidated(true);

    const hasInvalidItem = items.some((item) =>
      item.itemId <= 0 ||
      !item.name.trim() ||
      item.length < 0 ||
      item.width < 0 ||
      item.height < 0 ||
      item.carat < 0 ||
      item.quantity <= 0 ||
      item.price < 0,
    );

    if (header.supplierId <= 0 || items.length === 0 || hasInvalidItem || duplicatedVariants.size > 0 || !event.currentTarget.checkValidity()) {
      setErrorMessage("Revisa los campos marcados antes de guardar la compra.");
      return;
    }

    setIsSubmitting(true);
    setErrorMessage("");
    try {
      if (isEditing) {
        await updatePurchase(purchaseId, { ...header, items });
      } else {
        await createPurchase({ ...header, items });
      }
      navigate("/purchasing");
    } catch {
      setErrorMessage("No se pudo guardar la compra. Revisa los datos e intenta nuevamente.");
    } finally {
      setIsSubmitting(false);
    }
  };

  const title = isEditing ? "Editar compra" : "Nueva compra";

  return (
    <Container fluid>
      <PageBreadcrumb title={title} />
      <Row className="justify-content-center">
        <Col xxl={12}>
          <Form noValidate validated={wasValidated} onSubmit={handleSubmit}>
            <Card>
              <CardHeader className="border-light d-flex justify-content-end flex-wrap gap-2">
                <Button type="button" variant="outline-primary" size="sm" onClick={addItem} disabled={isSubmitting || isLoadingPurchase}>
                  <LuPlus className="me-1" /> Agregar articulo
                </Button>
                <Button type="button" variant="outline-secondary" size="sm" onClick={() => navigate("/purchasing")} disabled={isSubmitting}>
                  <LuArrowLeft className="me-1" /> Volver a compras
                </Button>
              </CardHeader>
              <CardBody>
                {(requestError || errorMessage) && <div className="alert alert-danger">{requestError || errorMessage}</div>}

                {isLoadingPurchase ? (
                  <div className="py-5 text-center text-muted">Cargando compra...</div>
                ) : (
                  <>

                    <Row className="g-3 mb-4 border-bottom pb-4">
                      <Form.Group as={Col} md={6} xl={4}><Form.Label>Proveedor</Form.Label><FormSelect required value={header.supplierId} onChange={e => setHeader(h => ({ ...h, supplierId: Number(e.target.value) }))}><option value={0}>Seleccionar proveedor</option>{suppliers.filter(s => s.isActive || s.id === header.supplierId).map(s => <option key={s.id} value={s.id}>{s.name} — {s.documentNumber}{s.isActive ? "" : " (Inactivo)"}</option>)}</FormSelect></Form.Group>
                      <Form.Group as={Col} md={3} xl={2}><Form.Label>Fecha de compra</Form.Label><Form.Control required type="date" value={header.purchaseDate} onChange={e => setHeader(h => ({ ...h, purchaseDate: e.target.value }))} /></Form.Group>
                      <Form.Group as={Col} md={3} xl={2}><Form.Label>Comprobante</Form.Label><FormSelect value={header.documentType} onChange={e => setHeader(h => ({ ...h, documentType: e.target.value }))}>{(references?.voucherTypes ?? []).map(option => <option key={option.code} value={option.code}>{option.name}</option>)}</FormSelect></Form.Group>
                      <Form.Group as={Col} md={4} xl={2}><Form.Label>Serie y número</Form.Label><Form.Control required value={header.documentNumber} onChange={e => setHeader(h => ({ ...h, documentNumber: e.target.value }))} /></Form.Group>
                      <Form.Group as={Col} md={2} xl={1}><Form.Label>Moneda</Form.Label><FormSelect value={header.currency} onChange={e => setHeader(h => ({ ...h, currency: e.target.value, exchangeRate: e.target.value === "PEN" ? 1 : h.exchangeRate }))}>{(references?.currencies ?? []).map(option => <option key={option.code} value={option.code}>{option.code}</option>)}</FormSelect></Form.Group>
                      <Form.Group as={Col} md={2} xl={1}><Form.Label>T. cambio</Form.Label><Form.Control required type="number" min="0.0001" step="0.0001" disabled={header.currency === "PEN"} value={header.exchangeRate} onChange={e => setHeader(h => ({ ...h, exchangeRate: Number(e.target.value) }))} /></Form.Group>
                      <Form.Group as={Col} md={3} xl={2}><Form.Label>Condición</Form.Label><FormSelect value={header.paymentTerm} onChange={e => setHeader(h => ({ ...h, paymentTerm: e.target.value, dueDate: e.target.value === "Cash" ? null : h.dueDate }))}>{(references?.paymentTerms ?? []).map(option => <option key={option.code} value={option.code}>{option.name}</option>)}</FormSelect></Form.Group>
                      <Form.Group as={Col} md={3} xl={2}><Form.Label>Vencimiento</Form.Label><Form.Control type="date" required={header.paymentTerm === "Credit"} disabled={header.paymentTerm === "Cash"} value={header.dueDate ?? ""} onChange={e => setHeader(h => ({ ...h, dueDate: e.target.value || null }))} /></Form.Group>
                      <Form.Group as={Col} md={3} xl={2}><Form.Label>Entrega estimada</Form.Label><Form.Control type="date" value={header.expectedDeliveryDate ?? ""} onChange={e => setHeader(h => ({ ...h, expectedDeliveryDate: e.target.value || null }))} /></Form.Group>
                      <Form.Group as={Col} md={3} xl={2}><Form.Label>Estado</Form.Label><FormSelect disabled={!isEditing} value={header.status} onChange={e => setHeader(h => ({ ...h, status: e.target.value }))}>{selectableStatuses.map(status => <option key={status.id} value={status.code}>{status.name}</option>)}</FormSelect></Form.Group>
                      <Form.Group as={Col} md={12} xl={4}><Form.Label>Observaciones</Form.Label><Form.Control value={header.notes ?? ""} onChange={e => setHeader(h => ({ ...h, notes: e.target.value || null }))} /></Form.Group>
                    </Row>

                    <div className="d-flex flex-column gap-4">
                      {items.map((item, index) => {
                        const subtotal = item.quantity * item.price;
                        const selectedGemId = gems.find((gem) => gem.itemId === item.itemId)?.id ?? 0;
                        const hasGemError = wasValidated && (item.itemId <= 0 || duplicatedVariants.has(purchaseVariantKey(item)));
                        const hasValidGem = wasValidated && item.itemId > 0 && !duplicatedVariants.has(purchaseVariantKey(item));
                        const hasInvalidDimensions = item.length < 0 || item.width < 0 || item.height < 0;

                        return (
                          <section key={`${item.itemId}-${index}`} className={index > 0 ? "border-top pt-4" : undefined}>
                            <div className="d-flex align-items-center justify-content-between mb-3">
                              <span className="text-muted fw-semibold">Articulo {index + 1}</span>
                              {items.length > 1 && (
                                <Button
                                  type="button"
                                  variant="outline-danger"
                                  size="sm"
                                  className="btn-icon"
                                  onClick={() => removeItem(index)}
                                  disabled={isSubmitting}
                                  title="Quitar articulo"
                                  aria-label="Quitar articulo"
                                >
                                  <TbTrash className="fs-lg" />
                                </Button>
                              )}
                            </div>

                            <Row className="g-3">
                              <Form.Group as={Col} md={6} xl={4} xxl={3}>
                                <Form.Label>Gema</Form.Label>
                                <Select<GemOption, false>
                                  inputId={`gem-${index}`}
                                  options={gemOptions}
                                  value={gemOptions.find((option) => option.value === selectedGemId) ?? null}
                                  onChange={(option) => handleItemChange(index, "itemId", option?.value ?? 0)}
                                  isDisabled={isSubmitting}
                                  isClearable
                                  placeholder="Seleccionar gema"
                                  noOptionsMessage={() => "No hay gemas disponibles"}
                                  aria-invalid={hasGemError}
                                  isInvalid={hasGemError}
                                  isValid={hasValidGem}
                                />
                                {hasGemError && (
                                  <div className="invalid-feedback d-block">
                                    {item.itemId <= 0 ? "Selecciona una gema." : "No puedes repetir la misma gema con iguales medidas y quilates."}
                                  </div>
                                )}
                              </Form.Group>
                              <Form.Group as={Col} md={6} xl={4} xxl={2}>
                                <Form.Label>Nombre</Form.Label>
                                <Form.Control type="text" value={item.name} readOnly placeholder="Se completa al elegir una gema" />
                              </Form.Group>
                              <Form.Group as={Col} md={6} xl={4} xxl={2}>
                                <Form.Label>Precio</Form.Label>
                                <InputGroup>
                                  <InputGroup.Text>S/</InputGroup.Text>
                                  <Form.Control type="number" value={item.price} onChange={(event) => handleItemChange(index, "price", event.target.value)} min="0" step="0.01" isInvalid={wasValidated && item.price < 0} disabled={isSubmitting} />
                                </InputGroup>
                              {wasValidated && item.price < 0 && <Form.Control.Feedback type="invalid" className="d-block">El precio no puede ser negativo.</Form.Control.Feedback>}
                              </Form.Group>
                              <Form.Group as={Col} xs={12} md={6} xl={6} xxl={2}>
                                <Form.Label>Medidas</Form.Label>
                                <InputGroup>
                                  <InputGroup.Text>L</InputGroup.Text>
                                  <Form.Control type="number" aria-label="Largo" value={item.length} onChange={(event) => handleItemChange(index, "length", event.target.value)} step="0.01" min="0" isInvalid={wasValidated && item.length < 0} disabled={isSubmitting} />
                                  <InputGroup.Text>A</InputGroup.Text>
                                  <Form.Control type="number" aria-label="Ancho" value={item.width} onChange={(event) => handleItemChange(index, "width", event.target.value)} step="0.01" min="0" isInvalid={wasValidated && item.width < 0} disabled={isSubmitting} />
                                  <InputGroup.Text>H</InputGroup.Text>
                                  <Form.Control type="number" aria-label="Alto" value={item.height} onChange={(event) => handleItemChange(index, "height", event.target.value)} step="0.01" min="0" isInvalid={wasValidated && item.height < 0} disabled={isSubmitting} />
                                </InputGroup>
                                <FormSelect className="mt-1" aria-label="Unidad de medida" value={item.measurementUnitId} onChange={(event) => handleItemChange(index, "measurementUnitId", event.target.value)} disabled={isSubmitting}>
                                  {references?.measurementUnits.map(unit => <option key={unit.id} value={unit.id}>{unit.name} ({unit.symbol})</option>)}
                                </FormSelect>
                              {wasValidated && hasInvalidDimensions && <Form.Control.Feedback type="invalid" className="d-block">Las medidas no pueden ser negativas.</Form.Control.Feedback>}
                              </Form.Group>
                              <Form.Group as={Col} xs={4} md={4} xl={2} xxl={1}>
                                <Form.Label>Ct</Form.Label>
                                <Form.Control type="number" value={item.carat} onChange={(event) => handleItemChange(index, "carat", event.target.value)} min="0" step="0.01" isInvalid={wasValidated && item.carat < 0} disabled={isSubmitting} />
                                {wasValidated && item.carat < 0 && <Form.Control.Feedback type="invalid">No puede ser negativo.</Form.Control.Feedback>}
                              </Form.Group>
                              <Form.Group as={Col} xs={4} md={4} xl={2} xxl={1}>
                                <Form.Label>Cant.</Form.Label>
                                <Form.Control type="number" value={item.quantity} onChange={(event) => handleItemChange(index, "quantity", event.target.value)} min="1" isInvalid={wasValidated && item.quantity <= 0} disabled={isSubmitting} />
                                {wasValidated && item.quantity <= 0 && <Form.Control.Feedback type="invalid">Mayor a cero.</Form.Control.Feedback>}
                              </Form.Group>
                              <Form.Group as={Col} xs={4} md={4} xl={2} xxl={1}>
                                <Form.Label>Subtotal</Form.Label>
                                <div className="form-control bg-light fw-semibold text-nowrap">{formatCurrency(subtotal)}</div>
                              </Form.Group>
                            </Row>
                          </section>
                        );
                      })}
                    </div>
                  </>
                )}
              </CardBody>
              <CardFooter className="border-light d-flex align-items-center justify-content-between flex-wrap gap-3">
                <div className="d-flex gap-3 align-items-end"><span>Subtotal: {formatCurrency(subtotal)}</span>{(["discount", "tax", "otherCosts"] as const).map(key => <Form.Group key={key}><Form.Label className="small">{{ discount: "Descuento", tax: "IGV", otherCosts: "Otros costos" }[key]}</Form.Label><Form.Control type="number" min="0" step="0.01" style={{ width: 110 }} value={header[key]} onChange={e => setHeader(h => ({ ...h, [key]: Number(e.target.value) }))} /></Form.Group>)}<strong>Total: {formatCurrency(total)}</strong></div>
                <div className="d-flex gap-2">
                  <Button type="button" variant="secondary" onClick={() => navigate("/purchasing")} disabled={isSubmitting}>
                    Cancelar
                  </Button>
                  <Button type="submit" variant="primary" disabled={isSubmitting || isLoadingPurchase}>
                    {isSubmitting ? "Guardando..." : "Guardar compra"}
                  </Button>
                </div>
              </CardFooter>
            </Card>
          </Form>
        </Col>
      </Row>
    </Container>
  );
};

export default PurchaseEditor;
