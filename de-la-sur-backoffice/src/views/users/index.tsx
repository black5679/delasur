import { type FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import { Alert, Badge, Button, Card, CardBody, CardHeader, Col, Container, Form, Modal, Row, Spinner, Table } from "react-bootstrap";
import { LuPencil, LuPlus, LuRefreshCw, LuSearch, LuShieldCheck, LuUserCheck, LuUsers } from "react-icons/lu";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import { usersApi } from "@/helpers/api/users.api";
import type { User, UserInput, UserRole } from "@/types/user";
import { FormSelect } from "@/components/wrappers/Select";

const emptyForm: UserInput = { firstName: "", lastName: "", email: "", password: "", roles: ["Operator"], isActive: true };
const roleOptions: { value: UserRole; label: string; description: string }[] = [
  { value: "Admin", label: "Administrador", description: "Acceso total y gestión de usuarios." },
  { value: "Operator", label: "Operador", description: "Acceso operativo al backoffice." },
  { value: "Customer", label: "Cliente", description: "Acceso a la cuenta y compras de la tienda." },
];
const roleLabel = (role: UserRole) => roleOptions.find(option => option.value === role)?.label ?? role;

const Users = () => {
  const [users, setUsers] = useState<User[]>([]);
  const [form, setForm] = useState<UserInput>(emptyForm);
  const [search, setSearch] = useState("");
  const [statusFilter, setStatusFilter] = useState("All");
  const [showForm, setShowForm] = useState(false);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");
  const [formError, setFormError] = useState("");

  const load = useCallback(async () => {
    setLoading(true); setError("");
    try { setUsers((await usersApi.getUsers()).data); }
    catch { setError("No se pudieron cargar los usuarios."); }
    finally { setLoading(false); }
  }, []);

  useEffect(() => { void load(); }, [load]);

  const filtered = useMemo(() => {
    const term = search.trim().toLocaleLowerCase("es");
    return users.filter(user => (statusFilter === "All" || String(user.isActive) === statusFilter)
      && (!term || `${user.firstName} ${user.lastName} ${user.email} ${user.roles.join(" ")}`.toLocaleLowerCase("es").includes(term)));
  }, [search, statusFilter, users]);

  const openNew = () => { setForm(emptyForm); setFormError(""); setShowForm(true); };
  const openEdit = (user: User) => { setForm({ ...user, password: "" }); setFormError(""); setShowForm(true); };

  const save = async (event: FormEvent) => {
    event.preventDefault(); setSaving(true); setFormError("");
    try {
      if (form.id) await usersApi.update(form.id, form);
      else await usersApi.create({ firstName: form.firstName, lastName: form.lastName, email: form.email, password: form.password, roles: form.roles });
      setShowForm(false); await load();
    } catch { setFormError("No se pudo guardar. Verifica el correo, la contraseña y las reglas de administradores."); }
    finally { setSaving(false); }
  };

  const activeUsers = users.filter(user => user.isActive).length;
  const admins = users.filter(user => user.roles.includes("Admin") && user.isActive).length;

  return <Container fluid className="users-module">
    <PageBreadcrumb title="Usuarios" />
    <Row className="g-3 mb-4">
      <Col md={4}><Card className="user-stat"><CardBody><span><LuUsers /></span><div><small>Usuarios registrados</small><strong>{users.length}</strong></div></CardBody></Card></Col>
      <Col md={4}><Card className="user-stat"><CardBody><span className="success"><LuUserCheck /></span><div><small>Usuarios activos</small><strong>{activeUsers}</strong></div></CardBody></Card></Col>
      <Col md={4}><Card className="user-stat"><CardBody><span className="warning"><LuShieldCheck /></span><div><small>Administradores</small><strong>{admins}</strong></div></CardBody></Card></Col>
    </Row>
    {error && <Alert variant="danger">{error}</Alert>}
    <Card className="users-card">
      <CardHeader className="users-toolbar"><div><span>Administración y accesos</span><h4>Equipo de trabajo</h4><p>Gestiona los datos, roles y acceso al sistema.</p></div><div className="users-actions"><label><LuSearch /><Form.Control placeholder="Buscar usuario" value={search} onChange={event => setSearch(event.target.value)} /></label><FormSelect value={statusFilter} onChange={event => setStatusFilter(event.target.value)}><option value="All">Todos</option><option value="true">Activos</option><option value="false">Inactivos</option></FormSelect><Button variant="light" className="btn-icon" onClick={() => void load()} title="Actualizar"><LuRefreshCw /></Button><Button onClick={openNew}><LuPlus className="me-1" />Nuevo usuario</Button></div></CardHeader>
      <CardBody className="p-0">
        {loading ? <div className="users-state"><Spinner size="sm" /> Cargando usuarios...</div> : <Table responsive hover className="users-table mb-0"><thead><tr><th>Usuario</th><th>Correo</th><th>Rol</th><th>Estado</th><th className="text-end">Acciones</th></tr></thead><tbody>{filtered.map(user => <tr key={user.id}><td><div className="user-identity"><span>{user.firstName[0]}{user.lastName[0]}</span><div><strong>{user.firstName} {user.lastName}</strong><small>Usuario #{user.id}</small></div></div></td><td>{user.email}</td><td>{user.roles.map(role => <Badge key={role} bg={role === "Admin" ? "primary-subtle" : role === "Customer" ? "info-subtle" : "secondary-subtle"} text={role === "Admin" ? "primary" : role === "Customer" ? "info" : "secondary"} className="me-1">{roleLabel(role)}</Badge>)}</td><td><span className={`user-status ${user.isActive ? "active" : "inactive"}`}><i />{user.isActive ? "Activo" : "Inactivo"}</span></td><td className="text-end"><Button size="sm" variant="light" className="btn-icon" onClick={() => openEdit(user)} title="Editar"><LuPencil /></Button></td></tr>)}{!filtered.length && <tr><td colSpan={5}><div className="users-state">No se encontraron usuarios.</div></td></tr>}</tbody></Table>}
      </CardBody>
    </Card>

    <Modal show={showForm} onHide={() => !saving && setShowForm(false)} centered><Form onSubmit={save}><Modal.Header closeButton><Modal.Title>{form.id ? "Editar usuario" : "Nuevo usuario"}</Modal.Title></Modal.Header><Modal.Body>{formError && <Alert variant="danger">{formError}</Alert>}<Row className="g-3"><Col md={6}><Form.Label>Nombres</Form.Label><Form.Control required maxLength={100} value={form.firstName} onChange={event => setForm(value => ({ ...value, firstName: event.target.value }))} /></Col><Col md={6}><Form.Label>Apellidos</Form.Label><Form.Control required maxLength={100} value={form.lastName} onChange={event => setForm(value => ({ ...value, lastName: event.target.value }))} /></Col><Col xs={12}><Form.Label>Correo electrónico</Form.Label><Form.Control required type="email" value={form.email} onChange={event => setForm(value => ({ ...value, email: event.target.value }))} /></Col><Col xs={12}><Form.Label>Roles</Form.Label><div className="user-role-options">{roleOptions.map(option => <Form.Check key={option.value} id={`user-role-${option.value}`} type="checkbox" checked={form.roles.includes(option.value)} onChange={event => setForm(value => ({ ...value, roles: event.target.checked ? [...value.roles, option.value] : value.roles.filter(role => role !== option.value) }))} label={<span><strong>{option.label}</strong><small>{option.description}</small></span>} />)}</div><Form.Text>Selecciona al menos un rol.</Form.Text></Col><Col md={6}><Form.Label>Estado</Form.Label><FormSelect disabled={!form.id} value={String(form.isActive)} onChange={event => setForm(value => ({ ...value, isActive: event.target.value === "true" }))}><option value="true">Activo</option><option value="false">Inactivo</option></FormSelect></Col><Col xs={12}><Form.Label>{form.id ? "Nueva contraseña (opcional)" : "Contraseña"}</Form.Label><Form.Control required={!form.id} minLength={8} type="password" value={form.password} onChange={event => setForm(value => ({ ...value, password: event.target.value }))} /><Form.Text>Mínimo 8 caracteres.</Form.Text></Col></Row></Modal.Body><Modal.Footer><Button variant="secondary" onClick={() => setShowForm(false)} disabled={saving}>Cancelar</Button><Button type="submit" disabled={saving}>{saving ? "Guardando..." : "Guardar usuario"}</Button></Modal.Footer></Form></Modal>
  </Container>;
};

export default Users;