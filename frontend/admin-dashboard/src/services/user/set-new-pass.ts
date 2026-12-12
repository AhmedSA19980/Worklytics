import { api } from "@/lib/axios";
import type { SetNewPasswordReq } from "@/types/user/req/newpass";

export async function setNewPassword(data: SetNewPasswordReq): Promise<number> {
  const response = await api.post<number>(
    "pass-chnage-pass-url",
    data,
  );
  return response.data;
}
