import { type FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import { Badge, Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Row, Spinner, Table } from "react-bootstrap";
import { LuBoxes, LuPlus, LuRefreshCw, LuSearch, LuWarehouse } from "react-icons/lu";
import { TbEdit, TbTrash } from "react-icons/tb";

import PageBreadcrumb from "@/components/PageBreadcrumb";
import Select from "@/components/wrappers/Select";
import { vaultsApi } from "@/helpers/api/vaults.api";
import type { Vault, VaultInput, VaultType } from "@/types/vault";

const emptyVault: VaultInput = { vaultTypeId: 0, name: "", isActive: true };
const formatNumber = (value: number) => new Intl.NumberFormat("es-PE").format(value);
type StatusOption = { value: "all" | "active" | "inactive"; label: string };
type VaultTypeOption = { value: number; label: string };
const statusOptions: StatusOption[] = [
  { value: "all", label: "Todos los estados" },
  { value: "active", label: "Activas" },
  { value: "inactive", label: "Inactivas" },
];

const Vaults = () => {
  const [vaults, setVaults] = useState<Vault[]>([]);
  const [types, setTypes] = useState<VaultType[]>([]);
  const [form, setForm] = useState<VaultInput>(emptyVault);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState<"all" | "active" | "inactive">("all");
  const [showEditor, setShowEditor] = useState(false);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");

  const load = useCallback(async () => {
    setLoading(true);
    setErrorMessage("");
    try {
      const [vaultResponse, typeResponse] = await Promise.all([vaultsApi.get(), vaultsApi.getTypes()]);
      setVaults(vaultResponse.data);
      setTypes(typeResponse.data);
    } catch {
      setErrorMessage("No se pudo cargar el catálogo de bóvedas.");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { void load(); }, [load]);

  const filteredVaults = useMemo(() => {
    const term = search.trim().toLocaleLowerCase("es");
    return vaults.filter((vault) => {
      const matchesSearch = !term || [vault.name, vault.vaultTypeName, vault.vaultTypeCode]
        .some((value) => value.toLocaleLowerCase("es").includes(term));
      const matchesStatus = statusFilter === "all" || (statusFilter === "active" ? vault.isActive : !vault.isActive);
      return matchesSearch && matchesStatus;
    });
  }, [search, statusFilter, vaults]);

  const openNew = () => {
    setEditingId(null);
    setForm({ ...emptyVault, vaultTypeId: types[0]?.id ?? 0 });
    setErrorMessage("");
    setShowEditor(true);
  };

  const openEdit = (vault: Vault) => {
    setEditingId(vault.id);
    setForm({ vaultTypeId: vault.vaultTypeId, name: vault.name, isActive: vault.isActive });
    setErrorMessage("");
    setShowEditor(true);
  };

  const save = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaving(true);
    setErrorMessage("");
    try {
      if (editingId) await vaultsApi.update(editingId, form);
      else await vaultsApi.create({ vaultTypeId: form.vaultTypeId, name: form.name });
      setShowEditor(false);
      await load();
    } catch {
      setErrorMessage("No se pudo guardar la bóveda. Verifica que el nombre no esté duplicado.");
    } finally {
      setSaving(false);
    }
  };

  const remove = async (vault: Vault) => {
    if (!window.confirm(`¿Desactivar la bóveda “${vault.name}”?`)) return;
    setErrorMessage("");
    try {
      await vaultsApi.delete(vault.id);
      await load();
    } catch {
      setErrorMessage("No se pudo desactivar la bóveda.");
    }
  };

  const totalStock = vaults.reduce((total, vault) => total + vault.availableQuantity, 0);
  const totalVariants = vaults.reduce((total, vault) => total + vault.stockVariants, 0);

  return (
    <Container fluid className="vaults-module">
      <PageBreadcrumb title="Bóvedas" />
      <Row className="g-3 mb-4">
        {[
          { label: "Bóvedas registradas", value: vaults.length, icon: <LuWarehouse /> },
          { label: "Bóvedas activas", value: vaults.filter((vault) => vault.isActive).length, icon: <LuWarehouse /> },
          { label: "Unidades almacenadas", value: formatNumber(totalStock), icon: <LuBoxes /> },
          { label: "Variantes de stock", value: formatNumber(totalVariants), icon: <LuBoxes /> },
        ].map((summary) => <Col sm={6} xl={3} key={summary.label}><Card className="vault-stat h-100"><CardBody className="d-flex align-items-center gap-3"><div className="avatar-lg bg-primary-subtle text-primary rounded-circle d-flex align-items-center justify-content-center fs-3">{summary.icon}</div><div><div className="text-muted">{summary.label}</div><div className="fs-3 fw-semibold">{summary.value}</div></div></CardBody></Card></Col>)}
      </Row>

      {errorMessage && <div className="alert alert-danger">{errorMessage}</div>}
      <Card className="vaults-card">
        <CardHeader className="vaults-toolbar">
          <div className="vaults-heading"><span>Inventario y almacenamiento</span><h4>Listado de bóvedas</h4><p>Incluye bóvedas activas, inactivas y sin existencias.</p></div>
          <div className="vaults-actions">
            <div className="vaults-search"><Form.Control type="search" placeholder="Buscar bóveda..." value={search} onChange={(event) => setSearch(event.target.value)} /><LuSearch /></div>
            <Select<StatusOption> className="vaults-status-select" aria-label="Filtrar por estado" options={statusOptions} value={statusOptions.find((option) => option.value === statusFilter)} onChange={(option) => setStatusFilter(option?.value ?? "all")} isSearchable={false} />
            <Button className="btn-icon" variant="outline-primary" onClick={() => void load()} disabled={loading}><LuRefreshCw /><span className="visually-hidden">Actualizar</span></Button>
            <Button onClick={openNew} disabled={types.length === 0}><LuPlus className="me-1" />Nueva bóveda</Button>
          </div>
        </CardHeader>
        <Table responsive hover className="vaults-table mb-0 align-middle">
          <thead><tr><th>Nombre</th><th>Tipo</th><th>Estado</th><th className="text-end">Existencias</th><th className="text-end">Variantes</th><th className="text-end">Acciones</th></tr></thead>
          <tbody>
            {loading && <tr><td colSpan={6} className="text-center py-5"><Spinner size="sm" className="me-2" />Cargando bóvedas...</td></tr>}
            {!loading && filteredVaults.map((vault) => <tr key={vault.id}><td><div className="fw-semibold"><LuWarehouse className="me-2 text-primary" />{vault.name}</div><div className="small text-muted">Bóveda #{vault.id}</div></td><td><Badge bg="primary-subtle" text="primary">{vault.vaultTypeCode}</Badge><span className="ms-2">{vault.vaultTypeName}</span></td><td><Badge bg={vault.isActive ? "success-subtle" : "secondary-subtle"} text={vault.isActive ? "success" : "secondary"}>{vault.isActive ? "Activa" : "Inactiva"}</Badge></td><td className="text-end fw-semibold">{formatNumber(vault.availableQuantity)}</td><td className="text-end">{formatNumber(vault.stockVariants)}</td><td className="text-end"><Button className="btn-icon" variant="light" size="sm" onClick={() => openEdit(vault)} title="Editar"><TbEdit /></Button>{" "}<Button className="btn-icon" variant="light" size="sm" onClick={() => void remove(vault)} title="Desactivar"><TbTrash /></Button></td></tr>)}
            {!loading && filteredVaults.length === 0 && <tr><td colSpan={6} className="text-center text-muted py-5">No hay bóvedas que coincidan con los filtros.</td></tr>}
          </tbody>
        </Table>
      </Card>

      <Modal show={showEditor} onHide={() => !saving && setShowEditor(false)} centered>
        <Form onSubmit={save}><Modal.Header closeButton><Modal.Title>{editingId ? "Editar bóveda" : "Nueva bóveda"}</Modal.Title></Modal.Header><Modal.Body>
          <Form.Group className="mb-3"><Form.Label>Nombre</Form.Label><Form.Control required maxLength={100} value={form.name} onChange={(event) => setForm((current) => ({ ...current, name: event.target.value }))} autoFocus /></Form.Group>
          <Form.Group className="mb-3"><Form.Label>Tipo de bóveda</Form.Label><Select<VaultTypeOption> aria-label="Tipo de bóveda" placeholder="Seleccionar tipo" options={types.map((type) => ({ value: type.id, label: `${type.code} — ${type.name}` }))} value={types.filter((type) => type.id === form.vaultTypeId).map((type) => ({ value: type.id, label: `${type.code} — ${type.name}` }))[0] ?? null} onChange={(option) => setForm((current) => ({ ...current, vaultTypeId: option?.value ?? 0 }))} isClearable /></Form.Group>
          {editingId && <Form.Check type="switch" label="Bóveda activa" checked={form.isActive} onChange={(event) => setForm((current) => ({ ...current, isActive: event.target.checked }))} />}
        </Modal.Body><Modal.Footer><Button variant="secondary" onClick={() => setShowEditor(false)} disabled={saving}>Cancelar</Button><Button type="submit" disabled={saving || form.vaultTypeId <= 0}>{saving ? "Guardando..." : "Guardar"}</Button></Modal.Footer></Form>
      </Modal>
    </Container>
  );
};

export default Vaults;
