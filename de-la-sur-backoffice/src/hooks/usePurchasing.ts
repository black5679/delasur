import { useCallback, useState } from "react";
import { AxiosError } from "axios";
import { purchasingApi } from "@/helpers/api/purchasing.api";
import type { Purchase, PurchaseDetail, PurchaseInput } from "@/types/purchasing";
import type { PageQuery } from "@/types/pagination";

const getErrorMessage = (error: unknown, fallback: string) => {
  const response = error as AxiosError<{ detail?: string; title?: string; message?: string }>;
  return response.response?.data?.detail ?? response.response?.data?.title ?? response.response?.data?.message ?? fallback;
};

const usePurchasing = () => {
  const [purchases, setPurchases] = useState<Purchase[]>([]);
  const [selectedPurchase, setSelectedPurchase] = useState<PurchaseDetail | null>(null);
  const [loading, setLoading] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");
  const [totalItems, setTotalItems] = useState(0);
  const [totalPages, setTotalPages] = useState(1);

  const getPurchases = useCallback(async (params: PageQuery = { page: 1, pageSize: 8 }) => {
    setLoading(true);
    setErrorMessage("");
    try {
      const response = await purchasingApi.get(params);
      setPurchases(response.data.items); setTotalItems(response.data.totalItems); setTotalPages(response.data.totalPages);
    } catch (error) {
      setErrorMessage(getErrorMessage(error, "No se pudieron cargar las compras."));
    } finally {
      setLoading(false);
    }
  }, []);

  const getPurchaseById = useCallback(async (purchaseId: number) => {
    setLoading(true);
    setErrorMessage("");
    try {
      const response = await purchasingApi.getById(purchaseId);
      setSelectedPurchase(response.data);
      return response.data;
    } catch (error) {
      setErrorMessage(getErrorMessage(error, "No se pudo cargar la compra."));
      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  const createPurchase = useCallback(async (payload: PurchaseInput) => {
    await purchasingApi.create(payload);
    await getPurchases();
  }, [getPurchases]);

  const updatePurchase = useCallback(async (purchaseId: number, payload: PurchaseInput) => {
    await purchasingApi.update(purchaseId, payload);
    await getPurchases();
  }, [getPurchases]);

  const deletePurchase = useCallback(async (purchaseId: number) => {
    await purchasingApi.delete(purchaseId);
    setPurchases((current) => current.filter((item) => item.id !== purchaseId));
  }, []);

  return {
    purchases,
    selectedPurchase,
    loading,
    errorMessage,
    totalItems,
    totalPages,
    getPurchases,
    getPurchaseById,
    createPurchase,
    updatePurchase,
    deletePurchase,
    setSelectedPurchase,
  };
};

export default usePurchasing;
