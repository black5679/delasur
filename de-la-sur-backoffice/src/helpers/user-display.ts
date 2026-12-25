import type { CurrentUser, UserRole } from "@/types/user";

const roleLabels: Record<UserRole, string> = {
  Admin: "Administrador",
  Operator: "Operador",
  Customer: "Cliente",
};

export const userFullName = (user: CurrentUser | null) =>
  user ? `${user.firstName} ${user.lastName}`.trim() : "Usuario";

export const userInitials = (user: CurrentUser | null) =>
  user ? `${user.firstName[0] ?? ""}${user.lastName[0] ?? ""}`.toUpperCase() : "U";

export const userRoleLabel = (user: CurrentUser | null) =>
  user?.roles.map(role => roleLabels[role]).join(", ") || "Usuario";
