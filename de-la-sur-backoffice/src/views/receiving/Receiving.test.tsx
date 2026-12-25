import type { SelectHTMLAttributes } from "react";
import { cleanup, fireEvent, render, screen, waitFor } from "@testing-library/react";
import { afterEach, expect, it, vi } from "vitest";
import { receivingApi } from "@/helpers/api/receiving.api";
import Receiving from "./index";

vi.mock("@/components/PageBreadcrumb", () => ({ default: () => null }));
vi.mock("@/components/wrappers/Select", () => ({
  FormSelect: (props: SelectHTMLAttributes<HTMLSelectElement>) => <select {...props} />,
}));
vi.mock("@/helpers/api/vaults.api", () => ({ vaultsApi: { get: vi.fn(async () => ({ data: [
  { id: 1, name: "Principal", vaultTypeName: "General", isActive: true },
  { id: 2, name: "Secundaria", vaultTypeName: "General", isActive: true },
] })) } }));
vi.mock("@/helpers/api/receiving.api", () => ({ receivingApi: {
  getPendingPurchases: vi.fn(async () => ({ data: [{
    id: 10, supplierName: "Proveedor", purchaseDate: "2026-11-08", documentNumber: "F001-10", currency: "PEN",
    items: [
      { purchaseItemId: 101, itemId: 1, name: "Gema", length: 5, width: 4, height: 3, carat: 1,
        measurementUnitSymbol: "mm", purchasedQuantity: 2, receivedQuantity: 1, pendingQuantity: 1, price: 10 },
      { purchaseItemId: 102, itemId: 1, name: "Gema", length: 7, width: 5, height: 4, carat: 2,
        measurementUnitSymbol: "mm", purchasedQuantity: 3, receivedQuantity: 1, pendingQuantity: 2, price: 20 },
    ],
  }] })),
  register: vi.fn(async () => ({})),
} }));

afterEach(() => { cleanup(); vi.clearAllMocks(); });

it("keeps allocations separate for two variants of the same article", async () => {
  render(<Receiving />);
  fireEvent.click(await screen.findByRole("button", { name: "Recibir" }));
  expect(screen.getByText("5 × 4 × 3 mm · 1 ct")).toBeInTheDocument();
  expect(screen.getByText("7 × 5 × 4 mm · 2 ct")).toBeInTheDocument();
  const vaults = screen.getAllByRole("combobox");
  fireEvent.change(vaults[0], { target: { value: "1" } });
  expect(vaults[1]).toHaveValue("0");
  fireEvent.change(vaults[1], { target: { value: "2" } });
  fireEvent.click(screen.getByRole("button", { name: "Confirmar entrada y mover stock" }));

  await waitFor(() => expect(receivingApi.register).toHaveBeenCalledWith({ purchaseId: 10, items: [
    { purchaseItemId: 101, itemId: 1, vaultId: 1, quantity: 1, price: 10 },
    { purchaseItemId: 102, itemId: 1, vaultId: 2, quantity: 2, price: 20 },
  ] }));
});
