import { api } from "@/lib/axios";
import type { addRoleToUserReq  } from "@/types/user/role/req/addroletouser";
import type { addRoleToUserRes  } from "@/types/user/role/res/addroletouser";



export async function AddRoleToUser(
  data: addRoleToUserReq,
): Promise<addRoleToUserRes> {
  const response = await api.post<addRoleToUserRes>(
    "pass-adduserorle-url",
    data,
  );
  return response.data;
}
