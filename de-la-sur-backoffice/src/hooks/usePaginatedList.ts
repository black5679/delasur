import { useMemo, useState } from "react";

const usePaginatedList = <T,>(items: T[]) => {
  const [pageIndex, setPageIndex] = useState(0);
  const [pageSize, setPageSizeState] = useState(10);
  const pageCount = Math.max(1, Math.ceil(items.length / pageSize));
  const safePageIndex = Math.min(pageIndex, pageCount - 1);
  const pageItems = useMemo(
    () => items.slice(safePageIndex * pageSize, (safePageIndex + 1) * pageSize),
    [items, pageSize, safePageIndex],
  );
  const setPageSize = (value: number) => { setPageSizeState(value); setPageIndex(0); };
  const resetPage = () => setPageIndex(0);

  return {
    pageItems,
    pageSize,
    pageCount,
    pageIndex: safePageIndex,
    setPageIndex,
    setPageSize,
    resetPage,
    start: items.length ? safePageIndex * pageSize + 1 : 0,
    end: Math.min((safePageIndex + 1) * pageSize, items.length),
  };
};

export default usePaginatedList;
