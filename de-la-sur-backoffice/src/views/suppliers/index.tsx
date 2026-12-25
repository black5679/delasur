import { type FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import { Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Row, Table } from "react-bootstrap";
import { TbEdit, TbTrash } from "react-icons/tb";
import { LuPlus } from "react-icons/lu";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import DeleteConfirmationModal from "@/components/table/DeleteConfirmationModal";
import ListTableState from "@/components/table/ListTableState";
import ListToolbar from "@/components/table/ListToolbar";
import TablePagination from "@/components/table/TablePagination";
import { suppliersApi } from "@/helpers/api/suppliers.api";
import type { Supplier, SupplierInput } from "@/types/supplier";
import { referenceDataApi } from "@/helpers/api/reference-data.api";
import type { ReferenceOption } from "@/types/reference-data";
import usePaginatedList from "@/hooks/usePaginatedList";
import { FormSelect } from "@/components/wrappers/Select";

const emptySupplier: SupplierInput = { name: "", documentType: "RUC", documentNumber: "", contactName: null, email: null, phone: null, address: null, notes: null, isActive: true };
const Suppliers = () => {
  const [suppliers, setSuppliers] = useState<Supplier[]>([]); const [editingId, setEditingId] = useState<number | null>(null);
  const [form, setForm] = useState<SupplierInput>(emptySupplier); const [show, setShow] = useState(false); const [error, setError] = useState("");
  const [documentTypes, setDocumentTypes] = useState<ReferenceOption[]>([]);
  const [loading, setLoading] = useState(true); const [deactivating, setDeactivating] = useState(false);
  const [selectedSupplier, setSelectedSupplier] = useState<Supplier | null>(null);
  const [search, setSearch] = useState(""); const [statusFilter, setStatusFilter] = useState("all");
  const load = useCallback(async () => { setLoading(true); try { setSuppliers((await suppliersApi.get()).data); } catch { setError("No se pudieron cargar los proveedores."); } finally { setLoading(false); } }, []);
  useEffect(() => { void load(); }, [load]);
  useEffect(() => { void referenceDataApi.get().then(response => setDocumentTypes(response.data.identityDocumentTypes)).catch(() => setError("No se pudieron cargar los tipos de documento.")); }, []);
  const openNew = () => { setEditingId(null); setForm(emptySupplier); setError(""); setShow(true); };
  const openEdit = (s: Supplier) => { setEditingId(s.id); setForm({ ...s }); setError(""); setShow(true); };
  const submit = async (event: FormEvent) => { event.preventDefault(); try { if (editingId) await suppliersApi.update(editingId, form); else await suppliersApi.create(form); setShow(false); await load(); } catch { setError("No se pudo guardar el proveedor. Verifica que el documento no esté duplicado."); } };
  const remove = async () => { if (!selectedSupplier) return; setDeactivating(true); try { await suppliersApi.delete(selectedSupplier.id); setSelectedSupplier(null); await load(); } catch { setError("No se pudo desactivar el proveedor."); } finally { setDeactivating(false); } };
  const field = (key: keyof SupplierInput, value: string | boolean) => setForm(current => ({ ...current, [key]: value || null }));
  const filteredSuppliers = useMemo(() => { const term = search.trim().toLocaleLowerCase("es"); return suppliers.filter(supplier => (!term || [supplier.name, supplier.documentNumber, supplier.contactName, supplier.email, supplier.phone].some(value => String(value ?? "").toLocaleLowerCase("es").includes(term))) && (statusFilter === "all" || String(supplier.isActive) === statusFilter)); }, [suppliers, search, statusFilter]);
  const pagination = usePaginatedList(filteredSuppliers);
  return <Container fluid><PageBreadcrumb title="Proveedores" />{error && <div className="alert alert-danger" role="alert">{error}</div>}<Card><CardHeader className="d-flex justify-content-between align-items-center"><div><h4 className="mb-1">Proveedores</h4><span className="text-muted">Administra los proveedores y sus datos de contacto.</span></div><Button onClick={openNew}><LuPlus className="me-1" />Nuevo proveedor</Button></CardHeader>
    <ListToolbar search={search} onSearchChange={value => { setSearch(value); pagination.resetPage(); }} searchPlaceholder="Buscar por nombre, documento o contacto" total={filteredSuppliers.length} pageSize={pagination.pageSize} onPageSizeChange={pagination.setPageSize} filters={<Col lg={3} md={6}><FormSelect aria-label="Filtrar proveedores por estado" value={statusFilter} onChange={event => { setStatusFilter(event.target.value); pagination.resetPage(); }}><option value="all">Todos los estados</option><option value="true">Activos</option><option value="false">Inactivos</option></FormSelect></Col>} />
    <Table responsive hover className="mb-0 align-middle"><thead><tr><th>Nombre</th><th>Documento</th><th>Contacto</th><th>Teléfono</th><th>Estado</th><th className="text-end">Acciones</th></tr></thead><tbody>
      {!loading && pagination.pageItems.map(s => <tr key={s.id}><td>{s.name}</td><td>{s.documentType} {s.documentNumber}</td><td>{s.contactName ?? s.email ?? "—"}</td><td>{s.phone ?? "—"}</td><td>{s.isActive ? "Activo" : "Inactivo"}</td><td className="text-end"><Button variant="light" size="sm" aria-label={`Editar ${s.name}`} title="Editar" onClick={() => openEdit(s)}><TbEdit /></Button>{" "}<Button variant="light" size="sm" aria-label={`Desactivar ${s.name}`} title="Desactivar" disabled={!s.isActive} onClick={() => setSelectedSupplier(s)}><TbTrash /></Button></td></tr>)}
      <ListTableState colSpan={6} loading={loading} isEmpty={!filteredSuppliers.length} emptyTitle={search || statusFilter !== "all" ? "No encontramos proveedores" : "Aún no hay proveedores"} emptyDescription={search || statusFilter !== "all" ? "Prueba con otros criterios de búsqueda." : "Crea el primer proveedor para verlo aquí."} />
    </tbody></Table>{!loading && filteredSuppliers.length > 0 ? <CardBody className="border-top"><TablePagination totalItems={filteredSuppliers.length} start={pagination.start} end={pagination.end} itemsName="proveedores" showInfo previousPage={() => pagination.setPageIndex(pagination.pageIndex - 1)} canPreviousPage={pagination.pageIndex > 0} pageCount={pagination.pageCount} pageIndex={pagination.pageIndex} setPageIndex={pagination.setPageIndex} nextPage={() => pagination.setPageIndex(pagination.pageIndex + 1)} canNextPage={pagination.pageIndex + 1 < pagination.pageCount} /></CardBody> : null}</Card>
    <Modal show={show} onHide={() => setShow(false)} size="lg"><Form onSubmit={submit}><Modal.Header closeButton><Modal.Title>{editingId ? "Editar" : "Nuevo"} proveedor</Modal.Title></Modal.Header><Modal.Body><Row className="g-3">
      <Form.Group as={Col} md={8}><Form.Label>Razón social / nombre</Form.Label><Form.Control required value={form.name} onChange={e => field("name", e.target.value)} /></Form.Group>
      <Form.Group as={Col} md={4}><Form.Label>Tipo documento</Form.Label><FormSelect value={form.documentType} onChange={e => field("documentType", e.target.value)}>{documentTypes.map(option => <option key={option.code} value={option.code}>{option.name}</option>)}</FormSelect></Form.Group>
      <Form.Group as={Col} md={4}><Form.Label>Número de documento</Form.Label><Form.Control required value={form.documentNumber} onChange={e => field("documentNumber", e.target.value)} /></Form.Group>
      <Form.Group as={Col} md={4}><Form.Label>Persona de contacto</Form.Label><Form.Control value={form.contactName ?? ""} onChange={e => field("contactName", e.target.value)} /></Form.Group>
      <Form.Group as={Col} md={4}><Form.Label>Teléfono</Form.Label><Form.Control value={form.phone ?? ""} onChange={e => field("phone", e.target.value)} /></Form.Group>
      <Form.Group as={Col} md={6}><Form.Label>Correo</Form.Label><Form.Control type="email" value={form.email ?? ""} onChange={e => field("email", e.target.value)} /></Form.Group>
      <Form.Group as={Col} md={6}><Form.Label>Dirección</Form.Label><Form.Control value={form.address ?? ""} onChange={e => field("address", e.target.value)} /></Form.Group>
      <Form.Group as={Col} md={10}><Form.Label>Observaciones</Form.Label><Form.Control as="textarea" value={form.notes ?? ""} onChange={e => field("notes", e.target.value)} /></Form.Group>
      <Form.Group as={Col} md={2} className="d-flex align-items-end"><Form.Check label="Activo" checked={form.isActive} onChange={e => field("isActive", e.target.checked)} /></Form.Group>
    </Row></Modal.Body><Modal.Footer><Button variant="secondary" onClick={() => setShow(false)}>Cancelar</Button><Button type="submit">Guardar</Button></Modal.Footer></Form></Modal>
    <DeleteConfirmationModal show={selectedSupplier !== null} onHide={() => setSelectedSupplier(null)} onConfirm={() => void remove()} selectedCount={1} modalTitle="Desactivar proveedor" confirmButtonText="Desactivar" processingButtonText="Desactivando..." cancelButtonText="Cancelar" isProcessing={deactivating}>¿Deseas desactivar al proveedor <strong>{selectedSupplier?.name}</strong>? Podrás reactivarlo editando su estado.</DeleteConfirmationModal>
  </Container>;
};
export default Suppliers;
