import { yupResolver } from "@hookform/resolvers/yup";
import type { AxiosError } from "axios";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { useNavigate, useSearchParams } from "react-router-dom";
import * as yup from "yup";

import { useAuthContext } from "@/context/useAuthContext";
import { usersApi } from "@/helpers/api/users.api";

type ProblemDetails = {
  detail?: string;
  title?: string;
};

const useLogin = () => {
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();
  const { saveSession } = useAuthContext();
  const [searchParams] = useSearchParams();

  const loginFormSchema = yup.object({
    email: yup.string().email("Ingresa un correo válido.").required("Ingresa tu correo electrónico."),
    password: yup.string().required("Ingresa tu contraseña."),
    rememberMe: yup.boolean().required(),
  });

  const { control, handleSubmit, setError } = useForm({
    resolver: yupResolver(loginFormSchema),
    defaultValues: {
      email: "",
      password: "",
      rememberMe: false,
    },
  });

  type LoginFormFields = yup.InferType<typeof loginFormSchema>;

  const redirectUser = () => {
    const redirectLink = searchParams.get("redirectTo");
    navigate(redirectLink ?? "/");
  };

  const login = handleSubmit(async (values: LoginFormFields) => {
    setLoading(true);
    try {
      const response = await usersApi.login(values);
      saveSession(response.data.accessToken, values.rememberMe);
      redirectUser();
    } catch (error: unknown) {
      const response = error as AxiosError<ProblemDetails>;
      const message = response.response?.data?.detail ?? "No se pudo iniciar sesión. Intenta nuevamente.";
      setError("email", { type: "server", message });
      setError("password", { type: "server", message });
    } finally {
      setLoading(false);
    }
  });

  return { loading, login, control };
};

export default useLogin;
