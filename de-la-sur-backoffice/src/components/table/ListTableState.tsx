import { LuInbox } from "react-icons/lu";

type ListTableStateProps = {
  colSpan: number;
  loading: boolean;
  isEmpty: boolean;
  emptyTitle?: string;
  emptyDescription?: string;
};

const ListTableState = ({ colSpan, loading, isEmpty, emptyTitle = "Sin resultados", emptyDescription }: ListTableStateProps) => {
  if (loading) {
    return <>{Array.from({ length: 5 }, (_, row) => (
      <tr key={row} aria-hidden="true">
        {Array.from({ length: colSpan }, (_, column) => <td key={column}><span className="placeholder-glow d-block"><span className="placeholder col-8 rounded" /></span></td>)}
      </tr>
    ))}</>;
  }

  if (!isEmpty) return null;

  return <tr><td colSpan={colSpan} className="text-center text-muted py-5">
    <LuInbox size={28} className="mb-2" aria-hidden="true" />
    <div className="fw-semibold text-body">{emptyTitle}</div>
    {emptyDescription ? <div className="small mt-1">{emptyDescription}</div> : null}
  </td></tr>;
};

export default ListTableState;
