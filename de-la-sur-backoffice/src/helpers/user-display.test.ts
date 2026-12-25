import { describe, expect, it } from "vitest";
import type { CurrentUser } from "@/types/user";
import { userFullName, userInitials, userRoleLabel } from "./user-display";

const user: CurrentUser = {
  id: 1,
  firstName: "Andre",
  lastName: "Ramirez",
  email: "andre@delasur.pe",
  roles: ["Admin", "Operator"],
};

describe("user display", () => {
  it("uses the authenticated user's name and initials", () => {
    expect(userFullName(user)).toBe("Andre Ramirez");
    expect(userInitials(user)).toBe("AR");
  });

  it("translates every assigned role", () => {
    expect(userRoleLabel(user)).toBe("Administrador, Operador");
  });

  it("provides safe labels while the profile is loading", () => {
    expect(userFullName(null)).toBe("Usuario");
    expect(userInitials(null)).toBe("U");
    expect(userRoleLabel(null)).toBe("Usuario");
  });
});
