import { render, screen } from "@testing-library/react";
import { MemoryRouter, Route, Routes } from "react-router-dom";
import { beforeEach, describe, expect, it, vi } from "vitest";
import type { AuthContextType } from "@/context/useAuthContext";
import ProtectedRoute from "./ProtectedRoute";

const auth = vi.hoisted(() => ({ value: {} as AuthContextType }));

vi.mock("@/context/useAuthContext", () => ({
  useAuthContext: () => auth.value,
}));

const renderRoute = () => render(
  <MemoryRouter initialEntries={["/restricted"]}>
    <Routes>
      <Route path="/sign-in" element={<div>Inicio de sesión</div>} />
      <Route path="/dashboard" element={<div>Resumen</div>} />
      <Route path="/restricted" element={
        <ProtectedRoute requiredRoles={["Admin"]}><div>Datos maestros</div></ProtectedRoute>
      } />
    </Routes>
  </MemoryRouter>,
);

describe("ProtectedRoute", () => {
  beforeEach(() => {
    auth.value = {
      token: undefined,
      isAuthenticated: false,
      user: null,
      saveSession: vi.fn(),
      removeSession: vi.fn(),
    };
  });

  it("redirects unauthenticated visitors to sign in", () => {
    renderRoute();
    expect(screen.getByText("Inicio de sesión")).toBeInTheDocument();
  });

  it("redirects users without the required role", () => {
    auth.value = {
      ...auth.value,
      token: "token",
      isAuthenticated: true,
      user: { id: 2, firstName: "Olivia", lastName: "Rojas", email: "o@dls.pe", roles: ["Operator"] },
    };
    renderRoute();
    expect(screen.getByText("Resumen")).toBeInTheDocument();
  });

  it("renders the module for an authorized user", () => {
    auth.value = {
      ...auth.value,
      token: "token",
      isAuthenticated: true,
      user: { id: 1, firstName: "Andre", lastName: "Ramirez", email: "a@dls.pe", roles: ["Admin"] },
    };
    renderRoute();
    expect(screen.getByText("Datos maestros")).toBeInTheDocument();
  });
});
