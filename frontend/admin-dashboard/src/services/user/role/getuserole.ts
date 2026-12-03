import { api } from "@/lib/axios";
import type { getUserRoleReq } from "@/types/user/role/req/userole";
import type { userRoleRes } from "@/types/user/role/res/userole";

export async function GetUserRole(
  userRoleId: getUserRoleReq,
): Promise<userRoleRes> {
  const response = await api.get<userRoleRes>(`pass--url/${userRoleId}`);
  return response.data;
}
