import { type FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import { Badge, Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Table } from "react-bootstrap";
import { LuPlus } from "react-icons/lu";
import { TbEdit, TbTrash } from "react-icons/tb";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import DeleteConfirmationModal from "@/components/table/DeleteConfirmationModal";
import ListTableState from "@/components/table/ListTableState";
import ListToolbar from "@/components/table/ListToolbar";
import TablePagination from "@/components/table/TablePagination";
import { slotTypesApi } from "@/helpers/api/slot-types.api";
import usePaginatedList from "@/hooks/usePaginatedList";
import type { SlotType, SlotTypeInput } from "@/types/slot-type";
import { FormSelect } from "@/components/wrappers/Select";

const emptyForm: SlotTypeInput = { code: "", name: "", materialType: "Gem", isActive: true };

const SlotTypes = () => {
  const [slots, setSlots] = useState<SlotType[]>([]);
  const [form, setForm] = useState<SlotTypeInput>(emptyForm);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [show, setShow] = useState(false);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [deactivating, setDeactivating] = useState(false);
  const [selectedSlot, setSelectedSlot] = useState<SlotType | null>(null);
  const [search, setSearch] = useState("");
  const [materialFilter, setMaterialFilter] = useState("all");

  const load = useCallback(async () => {
    setLoading(true);
    setError("");
    try { const slotsResponse = await slotTypesApi.get(); setSlots(slotsResponse.data); }
    catch { setError("No se pudieron cargar los tipos de espacio."); }
    finally { setLoading(false); }
  }, []);

  useEffect(() => { void load(); }, [load]);

  const openNew = () => {
    setEditingId(null);
    setForm(emptyForm);
    setError("");
    setShow(true);
  };

  const openEdit = (slot: SlotType) => {
    setEditingId(slot.id);
    setForm({ code: slot.code, name: slot.name, materialType: slot.materialType, isActive: slot.isActive });
    setError("");
    setShow(true);
  };

  const save = async (event: FormEvent) => {
    event.preventDefault();
    if (!form.code.trim() || !form.name.trim()) {
      setError("Completa el código y nombre.");
      return;
    }
    try {
      if (editingId) await slotTypesApi.update(editingId, form);
      else await slotTypesApi.create({ code: form.code, name: form.name, materialType: form.materialType });
      setShow(false);
      await load();
    } catch {
      setError("No se pudo guardar el espacio. Verifica que el código no esté duplicado.");
    }
  };

  const remove = async () => {
    if (!selectedSlot) return;
    setDeactivating(true);
    try {
      await slotTypesApi.delete(selectedSlot.id);
      setSelectedSlot(null);
      await load();
    } catch {
      setError("No se pudo desactivar el espacio.");
    } finally { setDeactivating(false); }
  };

  const filteredSlots = useMemo(() => { const term = search.trim().toLocaleLowerCase("es"); return slots.filter(slot => (!term || [slot.code, slot.name].some(value => value.toLocaleLowerCase("es").includes(term))) && (materialFilter === "all" || slot.materialType === materialFilter)); }, [slots, search, materialFilter]);
  const pagination = usePaginatedList(filteredSlots);

  return <Container fluid>
    <PageBreadcrumb title="Tipos de espacio" />
    {error && <div className="alert alert-danger">{error}</div>}
    <Card>
      <CardHeader className="d-flex justify-content-between align-items-center">
        <div><h4 className="mb-1">Espacios de producto</h4><span className="text-muted">Catálogo global de espacios disponibles para las recetas.</span></div>
        <Button onClick={openNew}><LuPlus className="me-1" />Nuevo espacio</Button>
      </CardHeader>
      <ListToolbar search={search} onSearchChange={value => { setSearch(value); pagination.resetPage(); }} searchPlaceholder="Buscar por código o nombre" total={filteredSlots.length} pageSize={pagination.pageSize} onPageSizeChange={pagination.setPageSize} filters={<Col lg={3} md={6}><FormSelect aria-label="Filtrar por materia prima" value={materialFilter} onChange={event => { setMaterialFilter(event.target.value); pagination.resetPage(); }}><option value="all">Todas las materias primas</option><option value="Gem">Gemas</option><option value="Metal">Metales</option></FormSelect></Col>} />
      <Table responsive hover className="mb-0 align-middle">
        <thead><tr><th>Código</th><th>Espacio</th><th>Materia prima</th><th>Estado</th><th className="text-end">Acciones</th></tr></thead>
        <tbody>
          {!loading && pagination.pageItems.map(slot => <tr key={slot.id}>
            <td>{slot.code}</td><td className="fw-semibold">{slot.name}</td>
            <td>{slot.materialType === "Gem" ? "Gema" : "Metal"}</td>
            <td><Badge bg={slot.isActive ? "success-subtle" : "secondary-subtle"} text={slot.isActive ? "success" : "secondary"}>{slot.isActive ? "Activo" : "Inactivo"}</Badge></td>
            <td className="text-end"><Button variant="light" size="sm" aria-label={`Editar ${slot.name}`} title="Editar" onClick={() => openEdit(slot)}><TbEdit /></Button>{" "}<Button variant="light" size="sm" aria-label={`Desactivar ${slot.name}`} title="Desactivar" disabled={!slot.isActive} onClick={() => setSelectedSlot(slot)}><TbTrash /></Button></td>
          </tr>)}
          <ListTableState colSpan={5} loading={loading} isEmpty={!filteredSlots.length} emptyTitle={search || materialFilter !== "all" ? "No encontramos tipos de espacio" : "Aún no hay tipos de espacio"} emptyDescription={search || materialFilter !== "all" ? "Prueba con otros criterios de búsqueda." : "Crea el primer tipo de espacio para verlo aquí."} />
        </tbody>
      </Table>
      {!loading && filteredSlots.length > 0 ? <CardBody className="border-top"><TablePagination totalItems={filteredSlots.length} start={pagination.start} end={pagination.end} itemsName="espacios" showInfo previousPage={() => pagination.setPageIndex(pagination.pageIndex - 1)} canPreviousPage={pagination.pageIndex > 0} pageCount={pagination.pageCount} pageIndex={pagination.pageIndex} setPageIndex={pagination.setPageIndex} nextPage={() => pagination.setPageIndex(pagination.pageIndex + 1)} canNextPage={pagination.pageIndex + 1 < pagination.pageCount} /></CardBody> : null}
    </Card>
    <Modal show={show} onHide={() => setShow(false)}>
      <Form onSubmit={save}><Modal.Header closeButton><Modal.Title>{editingId ? "Editar espacio" : "Nuevo espacio"}</Modal.Title></Modal.Header>
        <Modal.Body>
          <Form.Group className="mb-3"><Form.Label>Código</Form.Label><Form.Control required maxLength={30} value={form.code} onChange={event => setForm(current => ({ ...current, code: event.target.value.toUpperCase() }))} /></Form.Group>
          <Form.Group className="mb-3"><Form.Label>Nombre</Form.Label><Form.Control required maxLength={100} value={form.name} onChange={event => setForm(current => ({ ...current, name: event.target.value }))} /></Form.Group>
          <Form.Group className="mb-3"><Form.Label>Tipo de materia prima</Form.Label><FormSelect value={form.materialType} onChange={event => setForm(current => ({ ...current, materialType: event.target.value as "Gem" | "Metal" }))}><option value="Gem">Gema</option><option value="Metal">Metal</option></FormSelect></Form.Group>
          {editingId && <Form.Check type="switch" label="Espacio activo" checked={form.isActive} onChange={event => setForm(current => ({ ...current, isActive: event.target.checked }))} />}
        </Modal.Body>
        <Modal.Footer><Button variant="secondary" onClick={() => setShow(false)}>Cancelar</Button><Button type="submit">Guardar</Button></Modal.Footer>
      </Form>
    </Modal>
    <DeleteConfirmationModal show={selectedSlot !== null} onHide={() => setSelectedSlot(null)} onConfirm={() => void remove()} selectedCount={1} modalTitle="Desactivar tipo de espacio" confirmButtonText="Desactivar" processingButtonText="Desactivando..." cancelButtonText="Cancelar" isProcessing={deactivating}>¿Deseas desactivar el espacio <strong>{selectedSlot?.name}</strong>? Podrás reactivarlo editando su estado.</DeleteConfirmationModal>
  </Container>;
};

export default SlotTypes;
