import { type FormEvent, useCallback, useEffect, useMemo, useState } from "react";
import { Button, Card, CardBody, CardHeader, Col, Container, Form, InputGroup, Table } from "react-bootstrap";
import { LuBadgeDollarSign, LuSave } from "react-icons/lu";
import PageBreadcrumb from "@/components/PageBreadcrumb";
import ListTableState from "@/components/table/ListTableState";
import ListToolbar from "@/components/table/ListToolbar";
import TablePagination from "@/components/table/TablePagination";
import { pricingApi } from "@/helpers/api/commercial.api";
import usePaginatedList from "@/hooks/usePaginatedList";
import type { PricingItem } from "@/types/commercial";
import { FormSelect } from "@/components/wrappers/Select";

const Pricing = () => {
  const [items, setItems] = useState<PricingItem[]>([]);
  const [amounts, setAmounts] = useState<Record<number, string>>({});
  const [savingId, setSavingId] = useState<number | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [search, setSearch] = useState("");
  const [priceFilter, setPriceFilter] = useState("all");

  const load = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      const response = await pricingApi.get();
      setItems(response.data);
      setAmounts(Object.fromEntries(response.data.map(item => [item.itemStockId, item.amount?.toString() ?? ""])));
    } catch {
      setError("No se pudieron cargar los precios.");
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { void load(); }, [load]);

  const filteredItems = useMemo(() => { const term = search.trim().toLocaleLowerCase("es"); return items.filter(item => (!term || [item.name, item.vaultName].some(value => value.toLocaleLowerCase("es").includes(term))) && (priceFilter === "all" || (priceFilter === "priced" ? item.amount !== null : item.amount === null))); }, [items, search, priceFilter]);
  const pagination = usePaginatedList(filteredItems);

  const save = async (event: FormEvent, item: PricingItem) => {
    event.preventDefault();
    const amount = Number(amounts[item.itemStockId]);
    if (!Number.isFinite(amount) || amount <= 0) {
      setError("El precio debe ser mayor que cero.");
      return;
    }
    setSavingId(item.itemStockId);
    setError("");
    try {
      await pricingApi.set(item.itemStockId, amount, item.currency ?? "PEN");
      await load();
    } catch {
      setError("No se pudo guardar el precio.");
    } finally {
      setSavingId(null);
    }
  };

  return <Container fluid>
    <PageBreadcrumb title="Precios" />
    {error ? <div className="alert alert-danger" role="alert">{error}</div> : null}
    <Card>
      <CardHeader><h4 className="mb-1"><LuBadgeDollarSign className="me-2" />Precios por existencia</h4><span className="text-muted">Define el precio de venta disponible para cada existencia.</span></CardHeader>
      <ListToolbar search={search} onSearchChange={value => { setSearch(value); pagination.resetPage(); }} searchPlaceholder="Buscar por artículo o bóveda" total={filteredItems.length} pageSize={pagination.pageSize} onPageSizeChange={pagination.setPageSize} filters={<Col lg={3} md={6}><FormSelect aria-label="Filtrar por asignación de precio" value={priceFilter} onChange={event => { setPriceFilter(event.target.value); pagination.resetPage(); }}><option value="all">Todos los precios</option><option value="priced">Con precio</option><option value="unpriced">Sin precio</option></FormSelect></Col>} />
      <Table responsive hover className="mb-0 align-middle">
        <thead><tr><th>Artículo</th><th>Bóveda</th><th className="text-end">Stock</th><th>Precio</th><th className="text-end">Acción</th></tr></thead>
        <tbody>{!loading && pagination.pageItems.map(item => <tr key={item.itemStockId}>
          <td className="fw-semibold">{item.name}</td><td>{item.vaultName}</td><td className="text-end">{item.stock}</td>
          <td><Form onSubmit={event => void save(event, item)} id={`price-${item.itemStockId}`}><InputGroup size="sm"><InputGroup.Text>S/</InputGroup.Text><Form.Control aria-label={`Precio de ${item.name}`} type="number" min="0.01" step="0.01" value={amounts[item.itemStockId] ?? ""} onChange={event => setAmounts(current => ({ ...current, [item.itemStockId]: event.target.value }))} /></InputGroup></Form></td>
          <td className="text-end"><Button size="sm" type="submit" form={`price-${item.itemStockId}`} aria-label={`Guardar precio de ${item.name}`} disabled={savingId === item.itemStockId}><LuSave className="me-1" />{savingId === item.itemStockId ? "Guardando..." : "Guardar"}</Button></td>
        </tr>)}<ListTableState colSpan={5} loading={loading} isEmpty={!filteredItems.length} emptyTitle={search || priceFilter !== "all" ? "No encontramos existencias" : "Aún no hay existencias para valorizar"} emptyDescription={search || priceFilter !== "all" ? "Prueba con otros criterios de búsqueda." : "Las existencias disponibles aparecerán aquí."} /></tbody>
      </Table>
      {!loading && filteredItems.length > 0 ? <CardBody className="border-top"><TablePagination totalItems={filteredItems.length} start={pagination.start} end={pagination.end} itemsName="existencias" showInfo previousPage={() => pagination.setPageIndex(pagination.pageIndex - 1)} canPreviousPage={pagination.pageIndex > 0} pageCount={pagination.pageCount} pageIndex={pagination.pageIndex} setPageIndex={pagination.setPageIndex} nextPage={() => pagination.setPageIndex(pagination.pageIndex + 1)} canNextPage={pagination.pageIndex + 1 < pagination.pageCount} /></CardBody> : null}
    </Card>
  </Container>;
};

export default Pricing;
