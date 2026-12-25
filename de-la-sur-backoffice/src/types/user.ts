export type UserRole = "Admin" | "Operator" | "Customer";

export type User = {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  roles: UserRole[];
  isActive: boolean;
};

export type UserInput = {
  id?: number;
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  roles: UserRole[];
  isActive: boolean;
};

export type Users = User;
export type CurrentUser = Omit<User, "isActive">;
