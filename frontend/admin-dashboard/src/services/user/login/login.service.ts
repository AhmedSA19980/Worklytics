import { api } from "@/lib/axios";
import type { LoginFormReq } from "@/types/user/login/req/loginform";
import type { LoginRes } from "@/types/user/login/res/loginresult";

export async function login(credentials: LoginFormReq) {
  const response = await api.post<LoginRes>("/auth/login", credentials);

  return response.data;
}
