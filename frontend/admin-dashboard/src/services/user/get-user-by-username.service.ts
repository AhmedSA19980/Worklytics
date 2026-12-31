import { api } from "@/lib/axios";
import type { GeneralUser } from "@/types/user/res/GeneralUser";
import { UserNameReq } from "@/types/user/req/username";

export async function GetUserByUsername(
  username: UserNameReq,
): Promise<GeneralUser> {
  const response = await api.get<GeneralUser>(
    `get-userbyusername-url\ ${username}`,
  );
  return response.data;
}
