import { type FormEvent, useCallback, useEffect, useMemo, useState } from 'react'
import { Badge, Button, Card, CardHeader, Col, Container, Form, Modal, Row, Table } from 'react-bootstrap'
import { LuPlus } from 'react-icons/lu'
import { TbEdit } from 'react-icons/tb'
import PageBreadcrumb from '@/components/PageBreadcrumb'
import { masterDataApi } from '@/helpers/api/master-data.api'
import { slotTypesApi } from '@/helpers/api/slot-types.api'
import type { MasterDataInput, MasterDataItem } from '@/types/master-data'
import type { ProductType } from '@/types/slot-type'
import { FormSelect } from "@/components/wrappers/Select";

type Catalog = { key: string; label: string; extra?: 'symbol' | 'final' | 'parent'; protected?: boolean }

const catalogs: Catalog[] = [
  { key: 'identity-document-types', label: 'Tipos de documento' },
  { key: 'voucher-types', label: 'Tipos de comprobante' },
  { key: 'currencies', label: 'Monedas' },
  { key: 'payment-terms', label: 'Condiciones de pago' },
  { key: 'product-collections', label: 'Colecciones' },
  { key: 'product-subtypes', label: 'Subtipos de producto', extra: 'parent' },
  { key: 'gem-configurations', label: 'Configuraciones de gemas', protected: true },
  { key: 'weight-units', label: 'Unidades de peso', protected: true },
  { key: 'material-shapes', label: 'Formas de material' },
  { key: 'material-positions', label: 'Posiciones de material' },
  { key: 'material-types', label: 'Tipos de material', protected: true },
  { key: 'measurement-units', label: 'Unidades de medida', extra: 'symbol' },
  { key: 'complaint-statuses', label: 'Estados de reclamo', extra: 'final', protected: true },
  { key: 'purchase-statuses', label: 'Estados de compra', protected: true },
  { key: 'manufacturing-statuses', label: 'Estados de fabricación', protected: true },
  { key: 'electronic-invoice-statuses', label: 'Estados de comprobantes electrónicos', protected: true },
]

const emptyForm: MasterDataInput = {
  code: '', name: '', sortOrder: 0, isActive: true, parentId: null, symbol: null, isFinal: false,
}

const MasterData = () => {
  const [catalogKey, setCatalogKey] = useState(catalogs[0].key)
  const [items, setItems] = useState<MasterDataItem[]>([])
  const [form, setForm] = useState<MasterDataInput>(emptyForm)
  const [editingId, setEditingId] = useState<number | null>(null)
  const [show, setShow] = useState(false)
  const [error, setError] = useState('')
  const [productTypes, setProductTypes] = useState<ProductType[]>([])
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState('all')
  const catalog = useMemo(() => catalogs.find(x => x.key === catalogKey)!, [catalogKey])
  const filteredItems = useMemo(() => { const term = search.trim().toLocaleLowerCase('es'); return items.filter(item => (!term || [item.code, item.name, item.symbol].some(value => String(value ?? '').toLocaleLowerCase('es').includes(term))) && (statusFilter === 'all' || String(item.isActive) === statusFilter)) }, [items, search, statusFilter])

  const load = useCallback(async () => {
    try {
      setError('')
      const response = await masterDataApi.get(catalogKey)
      setItems(response.data)
    } catch {
      setError('No se pudieron cargar los datos maestros.')
    }
  }, [catalogKey])

  useEffect(() => {
    let active = true
    void masterDataApi.get(catalogKey).then(response => {
      if (active) setItems(response.data)
    }).catch(() => {
      if (active) setError('No se pudieron cargar los datos maestros.')
    })
    return () => { active = false }
  }, [catalogKey])
  useEffect(() => { void slotTypesApi.getProductTypes().then(response => setProductTypes(response.data)) }, [])

  const openNew = () => {
    setEditingId(null)
    setForm({ ...emptyForm, parentId: productTypes[0]?.id ?? null })
    setShow(true)
  }

  const openEdit = (item: MasterDataItem) => {
    setEditingId(item.id)
    setForm({ ...item })
    setShow(true)
  }

  const save = async (event: FormEvent) => {
    event.preventDefault()
    try {
      if (editingId) await masterDataApi.update(catalogKey, editingId, form)
      else await masterDataApi.create(catalogKey, form)
      setShow(false)
      await load()
    } catch {
      setError('No se pudo guardar. Verifica los datos y que el código no esté duplicado.')
    }
  }

  return <Container fluid>
    <PageBreadcrumb title="Datos maestros" />
    {error && <div className="alert alert-danger">{error}</div>}
    <Card>
      <CardHeader>
        <Row className="align-items-end g-3">
          <Col md={6} lg={4}>
            <Form.Label>Catálogo</Form.Label>
            <FormSelect value={catalogKey} onChange={event => { setCatalogKey(event.target.value); setSearch(''); setStatusFilter('all') }}>
              {catalogs.map(option => <option key={option.key} value={option.key}>{option.label}</option>)}
            </FormSelect>
          </Col>
          <Col className="text-md-end">
            {!catalog.protected && <Button onClick={openNew}><LuPlus className="me-1" />Nuevo registro</Button>}
          </Col>
        </Row>
        {catalog.protected && <small className="text-muted d-block mt-2">Catálogo estructural: se puede cambiar la descripción y el orden, pero no crear ni desactivar registros.</small>}
      </CardHeader>
      <CardHeader className="border-top"><Row className="g-2"><Col md={8}><Form.Control type="search" placeholder="Buscar por código o nombre" value={search} onChange={event => setSearch(event.target.value)} /></Col><Col md={4}><FormSelect aria-label="Filtrar por estado" value={statusFilter} onChange={event => setStatusFilter(event.target.value)}><option value="all">Todos los estados</option><option value="true">Activos</option><option value="false">Inactivos</option></FormSelect></Col></Row></CardHeader>
      <Table responsive hover className="mb-0 align-middle">
        <thead><tr><th>Código</th><th>Nombre</th>{catalog.extra === 'parent' && <th>Tipo de producto</th>}{catalog.extra === 'symbol' && <th>Símbolo</th>}{catalog.extra === 'final' && <th>Final</th>}<th>Orden</th><th>Estado</th><th className="text-end">Acciones</th></tr></thead>
        <tbody>
          {filteredItems.map(item => <tr key={item.id}>
            <td>{item.code}</td><td className="fw-semibold">{item.name}</td>
            {catalog.extra === 'parent' && <td>{productTypes.find(type => type.id === item.parentId)?.name ?? '—'}</td>}
            {catalog.extra === 'symbol' && <td>{item.symbol}</td>}
            {catalog.extra === 'final' && <td>{item.isFinal ? 'Sí' : 'No'}</td>}
            <td>{item.sortOrder}</td>
            <td><Badge bg={item.isActive ? 'success-subtle' : 'secondary-subtle'} text={item.isActive ? 'success' : 'secondary'}>{item.isActive ? 'Activo' : 'Inactivo'}</Badge></td>
            <td className="text-end"><Button variant="light" size="sm" aria-label={`Editar ${item.name}`} onClick={() => openEdit(item)}><TbEdit /></Button></td>
          </tr>)}
          {!filteredItems.length && <tr><td colSpan={7} className="text-center text-muted py-5">No hay registros que coincidan con los filtros.</td></tr>}
        </tbody>
      </Table>
    </Card>
    <Modal show={show} onHide={() => setShow(false)}>
      <Form onSubmit={save}>
        <Modal.Header closeButton><Modal.Title>{editingId ? `Editar ${catalog.label}` : `Nuevo: ${catalog.label}`}</Modal.Title></Modal.Header>
        <Modal.Body>
          <Form.Group className="mb-3"><Form.Label>Código</Form.Label><Form.Control required maxLength={100} disabled={editingId !== null} value={form.code} onChange={event => setForm(current => ({ ...current, code: event.target.value }))} /></Form.Group>
          <Form.Group className="mb-3"><Form.Label>Nombre</Form.Label><Form.Control required maxLength={100} value={form.name} onChange={event => setForm(current => ({ ...current, name: event.target.value }))} /></Form.Group>
          <Form.Group className="mb-3"><Form.Label>Orden</Form.Label><Form.Control required type="number" min={0} value={form.sortOrder} onChange={event => setForm(current => ({ ...current, sortOrder: Number(event.target.value) }))} /></Form.Group>
          {catalog.extra === 'parent' && <Form.Group className="mb-3"><Form.Label>Tipo de producto</Form.Label><FormSelect required value={form.parentId ?? ''} onChange={event => setForm(current => ({ ...current, parentId: Number(event.target.value) }))}>{productTypes.map(type => <option key={type.id} value={type.id}>{type.name}</option>)}</FormSelect></Form.Group>}
          {catalog.extra === 'symbol' && <Form.Group className="mb-3"><Form.Label>Símbolo</Form.Label><Form.Control required maxLength={10} value={form.symbol ?? ''} onChange={event => setForm(current => ({ ...current, symbol: event.target.value }))} /></Form.Group>}
          {catalog.extra === 'final' && <Form.Check className="mb-3" type="switch" label="Estado final" checked={form.isFinal ?? false} onChange={event => setForm(current => ({ ...current, isFinal: event.target.checked }))} />}
          <Form.Check type="switch" label="Registro activo" disabled={catalog.protected} checked={form.isActive} onChange={event => setForm(current => ({ ...current, isActive: event.target.checked }))} />
        </Modal.Body>
        <Modal.Footer><Button variant="secondary" onClick={() => setShow(false)}>Cancelar</Button><Button type="submit">Guardar</Button></Modal.Footer>
      </Form>
    </Modal>
  </Container>
}

export default MasterData
