import { api } from "@/lib/axios";
import { CurrentUserRes } from "@/types/user/res/currentuser";

export async function getCurrentUser(): Promise<CurrentUserRes> {
  const response = await api.get<CurrentUserRes>("/bff/api/auth/me");
  return response.data;
}
