import {
  createColumnHelper,
  getCoreRowModel,
  getSortedRowModel,
  type Row as TableRow,
  type SortingState,
  type Table as TableType,
  useReactTable,
} from "@tanstack/react-table";
import { useEffect, useMemo, useState } from "react";
import { useNavigate } from "react-router-dom";
import { Badge, Button, Card, CardBody, CardFooter, CardHeader, Col, Row } from "react-bootstrap";
import { LuCheck, LuPlus, LuRefreshCw, LuSearch, LuShoppingBag, LuUsers } from "react-icons/lu";
import { TbEdit, TbTrash } from "react-icons/tb";

import Select from "@/components/wrappers/Select";
import Tooltip from "@/components/wrappers/Tooltip";
import DataTable from "@/components/table/DataTable.tsx";
import DeleteConfirmationModal from "@/components/table/DeleteConfirmationModal.tsx";
import TablePagination from "@/components/table/TablePagination.tsx";
import usePurchasing from "@/hooks/usePurchasing";
import { purchasingApi } from "@/helpers/api/purchasing.api";
import type { Purchase } from "@/types/purchasing";

type PurchaseStatusOption = { value: string; label: string };
type PageSizeOption = { value: number; label: string };

const purchaseStatusOptions: PurchaseStatusOption[] = [
  { value: "all", label: "Todos los estados" },
  { value: "Pending", label: "Pendientes" },
  { value: "Confirmed", label: "Confirmadas" },
  { value: "Received", label: "Recibidas" },
  { value: "Cancelled", label: "Canceladas" },
];
const pageSizeOptions: PageSizeOption[] = [5, 8, 10, 15, 20].map((value) => ({ value, label: value.toString() }));

const columnHelper = createColumnHelper<Purchase>();

const formatCurrency = (value: number, currency = "PEN") => new Intl.NumberFormat("es-PE", {
  style: "currency",
  currency,
  maximumFractionDigits: 2,
}).format(value);

const formatDate = (value: string) => {
  const [year, month, day] = value.slice(0, 10).split("-").map(Number);
  const date = new Date(year, month - 1, day);

  return Number.isNaN(date.getTime())
    ? value
    : new Intl.DateTimeFormat("es-PE", { year: "numeric", month: "short", day: "2-digit" }).format(date);
};

const statusPresentation: Record<string, { label: string; background: string; text: string }> = {
  Pending: { label: "Pendiente", background: "warning-subtle", text: "warning" },
  Received: { label: "Recibida", background: "info-subtle", text: "info" },
  Confirmed: { label: "Confirmada", background: "success-subtle", text: "success" },
  Cancelled: { label: "Cancelada", background: "danger-subtle", text: "danger" },
};

const PurchasesCard = () => {
  const { purchases, totalItems, totalPages, loading, errorMessage: requestError, getPurchases, deletePurchase } = usePurchasing();
  const navigate = useNavigate();
  const [globalFilter, setGlobalFilter] = useState("");
  const [sorting, setSorting] = useState<SortingState>([]);
  const [pagination, setPagination] = useState({ pageIndex: 0, pageSize: 8 });
  const [selectedRowIds, setSelectedRowIds] = useState<Record<string, boolean>>({});
  const [showDeleteModal, setShowDeleteModal] = useState(false);
  const [isDeleting, setIsDeleting] = useState(false);
  const [deleteError, setDeleteError] = useState("");
  const [actionError, setActionError] = useState("");
  const [confirmingId, setConfirmingId] = useState<number | null>(null);
  const [purchaseToConfirm, setPurchaseToConfirm] = useState<Purchase | null>(null);
  const [statusFilter, setStatusFilter] = useState("all");

  const summary = useMemo(() => ({
    total: purchases.length,
    confirmed: purchases.filter((purchase) => purchase.status === "Confirmed").length,
    pending: purchases.filter((purchase) => purchase.status === "Pending").length,
    suppliers: new Set(purchases.map((purchase) => purchase.supplierId)).size,
  }), [purchases]);

  const columns = [
    {
      id: "select",
      header: ({ table }: { table: TableType<Purchase> }) => (
        <input
          type="checkbox"
          className="form-check-input form-check-input-light fs-14"
          checked={table.getIsAllRowsSelected()}
          onChange={table.getToggleAllRowsSelectedHandler()}
          disabled={loading || isDeleting}
        />
      ),
      cell: ({ row }: { row: TableRow<Purchase> }) => (
        <input
          type="checkbox"
          className="form-check-input form-check-input-light fs-14"
          checked={row.getIsSelected()}
          onChange={row.getToggleSelectedHandler()}
          disabled={loading || isDeleting}
        />
      ),
      enableSorting: false,
      enableColumnFilter: false,
    },
    columnHelper.accessor("id", {
      header: "Compra",
      cell: ({ getValue }) => <span className="fw-semibold text-primary">#{getValue().toString().padStart(5, "0")}</span>,
    }),
    columnHelper.accessor("purchaseDate", {
      header: "Fecha",
      cell: ({ getValue }) => formatDate(getValue()),
    }),
    columnHelper.accessor("supplierName", {
      header: "Proveedor",
      cell: ({ getValue }) => <div className="d-flex align-items-center gap-2"><div className="avatar-sm rounded-circle bg-primary-subtle text-primary d-flex align-items-center justify-content-center fw-semibold">{getValue().trim().charAt(0).toUpperCase()}</div><span className="fw-semibold">{getValue()}</span></div>,
    }),
    columnHelper.accessor("documentNumber", {
      header: "Comprobante",
      cell: ({ getValue, row }) => <div><div className="fw-medium">{getValue()}</div><span className="text-muted small">Moneda: {row.original.currency}</span></div>,
    }),
    columnHelper.accessor("status", {
      header: "Estado",
      cell: ({ getValue }) => { const presentation = statusPresentation[getValue()] ?? { label: getValue(), background: "secondary-subtle", text: "secondary" }; return <Badge bg={presentation.background} text={presentation.text} className="px-2 py-1">{presentation.label}</Badge>; },
    }),
    columnHelper.accessor("total", {
      header: "Total",
      cell: ({ getValue, row }) => <div className="text-end fw-semibold text-nowrap">{formatCurrency(getValue(), row.original.currency)}</div>,
    }),
    {
      header: "Acciones",
      cell: ({ row }: { row: TableRow<Purchase> }) => (
        <div className="d-flex justify-content-end gap-1">
          {row.original.status === "Pending" &&
            <Tooltip text="Confirmar compra" className="d-inline-flex">
              <Button
                variant="outline-success"
                size="sm"
                className="btn-icon rounded-circle"
                onClick={() => setPurchaseToConfirm(row.original)}
                disabled={loading || isDeleting || confirmingId !== null}
                aria-label={`Confirmar compra ${row.original.id}`}
              >
                <LuCheck className="fs-lg" />
              </Button>
            </Tooltip>}
          <Button
            variant="default"
            size="sm"
            className="btn-icon rounded-circle"
            onClick={() => navigate(`/purchasing/${row.original.id}/edit`)}
            disabled={loading || isDeleting}
            title="Editar compra"
          >
            <TbEdit className="fs-lg" />
          </Button>
          <Button
            variant="default"
            size="sm"
            className="btn-icon rounded-circle"
            onClick={() => {
              setSelectedRowIds({ [row.original.id.toString()]: true });
              setShowDeleteModal(true);
            }}
            disabled={loading || isDeleting}
            title="Cancelar compra"
          >
            <TbTrash className="fs-lg" />
          </Button>
        </div>
      ),
    },
  ];

  const table = useReactTable({
    data: purchases,
    columns,
    state: { sorting, globalFilter, pagination, rowSelection: selectedRowIds },
    onSortingChange: setSorting,
    onGlobalFilterChange: setGlobalFilter,
    onPaginationChange: setPagination,
    onRowSelectionChange: setSelectedRowIds,
    getRowId: (purchase) => purchase.id.toString(),
    getCoreRowModel: getCoreRowModel(),
    getSortedRowModel: getSortedRowModel(),
    manualPagination: true,
    pageCount: totalPages,
    enableColumnFilters: true,
    enableRowSelection: true,
  });

  const pageIndex = table.getState().pagination.pageIndex;
  const pageSize = table.getState().pagination.pageSize;
  const start = pageIndex * pageSize + 1;
  const end = Math.min(start + pageSize - 1, totalItems);

  useEffect(() => {
    void getPurchases({ page: pagination.pageIndex + 1, pageSize: pagination.pageSize, search: globalFilter || undefined, status: statusFilter === "all" ? undefined : statusFilter });
  }, [getPurchases, pagination.pageIndex, pagination.pageSize, globalFilter, statusFilter]);

  const handleDelete = async () => {
    const selectedIds = Object.keys(selectedRowIds).map(Number);
    if (selectedIds.length === 0) return;

    setIsDeleting(true);
    setDeleteError("");
    try {
      await Promise.all(selectedIds.map(deletePurchase));
      setSelectedRowIds({});
      setPagination((current) => ({ ...current, pageIndex: 0 }));
      setShowDeleteModal(false);
    } catch {
      setDeleteError("No se pudieron cancelar todas las compras seleccionadas.");
      await getPurchases();
    } finally {
      setIsDeleting(false);
    }
  };

  const handleConfirm = async () => {
    if (!purchaseToConfirm) return;
    const purchaseId = purchaseToConfirm.id;
    setConfirmingId(purchaseId);
    setActionError("");
    try {
      await purchasingApi.confirm(purchaseId);
      await getPurchases({
        page: pagination.pageIndex + 1,
        pageSize: pagination.pageSize,
        search: globalFilter || undefined,
        status: statusFilter === "all" ? undefined : statusFilter,
      });
      setPurchaseToConfirm(null);
    } catch {
      setActionError("No se pudo confirmar la compra. Actualiza la bandeja e inténtalo nuevamente.");
    } finally {
      setConfirmingId(null);
    }
  };

  const closeDeleteModal = () => {
    if (!isDeleting) setShowDeleteModal(false);
  };

  return (
    <>
      <Row className="g-3 mb-4">
        {[
          { label: "Total de compras", value: summary.total, icon: <LuShoppingBag />, color: "primary" },
          { label: "Confirmadas", value: summary.confirmed, icon: <LuShoppingBag />, color: "success" },
          { label: "Pendientes", value: summary.pending, icon: <LuShoppingBag />, color: "warning" },
          { label: "Proveedores", value: summary.suppliers, icon: <LuUsers />, color: "info" },
        ].map((item) => <Col sm={6} xl={3} key={item.label}><Card className="h-100 border-0 shadow-sm"><CardBody className="d-flex align-items-center justify-content-between"><div><div className="text-muted small text-uppercase fw-semibold mb-2">{item.label}</div><div className="fs-2 fw-bold lh-1">{item.value}</div></div><div className={`avatar-lg rounded-circle bg-${item.color}-subtle text-${item.color} d-flex align-items-center justify-content-center fs-3`}>{item.icon}</div></CardBody></Card></Col>)}
      </Row>

      <Card className="purchases-card">
        <CardHeader className="purchases-toolbar">
          <div className="purchases-heading">
            <span>Abastecimiento y proveedores</span>
            <h4>Órdenes de compra</h4>
            <p>Consulta y administra las compras registradas a proveedores.</p>
          </div>
          <div className="purchases-actions">
            <div className="purchases-search">
              <input
                type="search"
                className="form-control"
                placeholder="Buscar proveedor o comprobante..."
                value={globalFilter}
                onChange={(event) => { setGlobalFilter(event.target.value); setPagination(current => ({ ...current, pageIndex: 0 })); }}
              />
              <LuSearch />
            </div>
            <Select<PurchaseStatusOption>
              className="purchases-status-select"
              aria-label="Filtrar por estado"
              options={purchaseStatusOptions}
              value={purchaseStatusOptions.find((option) => option.value === statusFilter)}
              onChange={(option) => {
                setStatusFilter(option?.value ?? "all");
                setPagination((current) => ({ ...current, pageIndex: 0 }));
              }}
              isSearchable={false}
            />
            {Object.keys(selectedRowIds).length > 0 && (
              <Button variant="outline-danger" onClick={() => setShowDeleteModal(true)} disabled={loading || isDeleting}>
                <TbTrash className="me-1" /> Cancelar ({Object.keys(selectedRowIds).length})
              </Button>
            )}
            <Button variant="outline-secondary" className="btn-icon" onClick={() => void getPurchases()} disabled={loading || isDeleting} title="Actualizar"><LuRefreshCw /></Button>
            <Select<PageSizeOption>
              className="purchases-page-size-select"
              aria-label="Filas por página"
              options={pageSizeOptions}
              value={pageSizeOptions.find((option) => option.value === pageSize)}
              onChange={(option) => table.setPageSize(option?.value ?? 8)}
              isDisabled={loading || isDeleting}
              isSearchable={false}
            />
            <Button variant="primary" onClick={() => navigate("/purchasing/new")} disabled={loading || isDeleting}>
              <LuPlus className="fs-sm me-1" /> Nueva compra
            </Button>
          </div>
        </CardHeader>

      {(requestError || deleteError || actionError) && <div className="alert alert-danger m-3 mb-0">{requestError || deleteError || actionError}</div>}

      <DataTable<Purchase> table={table} className="border-top" emptyMessage={loading ? "Cargando compras..." : statusFilter !== "all" || globalFilter ? "No hay compras que coincidan con los filtros." : "Aún no hay compras registradas."} />
      {table.getRowModel().rows.length > 0 && (
        <CardFooter className="border-0">
          <TablePagination
            totalItems={totalItems}
            start={start}
            end={end}
            itemsName="compras"
            showInfo
            previousPage={table.previousPage}
            canPreviousPage={table.getCanPreviousPage()}
            pageCount={table.getPageCount()}
            pageIndex={pageIndex}
            setPageIndex={table.setPageIndex}
            nextPage={table.nextPage}
            canNextPage={table.getCanNextPage()}
          />
        </CardFooter>
      )}

      <DeleteConfirmationModal
        show={purchaseToConfirm !== null}
        onHide={() => { if (confirmingId === null) setPurchaseToConfirm(null); }}
        onConfirm={() => void handleConfirm()}
        selectedCount={1}
        modalTitle="Confirmar orden de compra"
        confirmButtonText="Confirmar compra"
        confirmButtonVariant="success"
        processingButtonText="Confirmando..."
        cancelButtonText="Cancelar"
        isProcessing={confirmingId !== null}
      >
        ¿Deseas confirmar la compra <strong>#{purchaseToConfirm?.id.toString().padStart(5, "0")}</strong> de <strong>{purchaseToConfirm?.supplierName}</strong>? Después quedará disponible para registrar su entrada de mercadería.
      </DeleteConfirmationModal>

      <DeleteConfirmationModal
        show={showDeleteModal}
        onHide={closeDeleteModal}
        onConfirm={() => void handleDelete()}
        selectedCount={Object.keys(selectedRowIds).length}
        itemName="compras"
        modalTitle="Confirmar cancelación"
        confirmButtonText="Cancelar compras"
        cancelButtonText="Cancelar"
        isProcessing={isDeleting}
        processingButtonText="Cancelando..."
      />
      </Card>
    </>
  );
};

export default PurchasesCard;
