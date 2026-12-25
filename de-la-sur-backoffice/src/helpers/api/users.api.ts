import type { CurrentUser, User, UserInput } from "@/types/user";
import httpClient from "../httpClient";

export const usersApi = {
  login: (data: LoginRequest) => httpClient.post<AuthenticationResponse>("/users/login", data),
  logout: () => httpClient.post<void>("/users/logout"),
  getCurrent: () => httpClient.get<CurrentUser>("/users/me"),
  getUsers: () => httpClient.get<User[]>("/users"),
  create: (data: Omit<UserInput, "id" | "isActive">) => httpClient.post<{ id: number }>("/users", data),
  update: (id: number, data: UserInput) => httpClient.put<void>(`/users/${id}`, { ...data, id }),
};

export type LoginRequest = { email: string; password: string; rememberMe: boolean };
export type AuthenticationResponse = { accessToken: string };
