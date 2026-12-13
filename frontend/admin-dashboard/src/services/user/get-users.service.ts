import { api } from "@/lib/axios";
import type { GeneralUser } from "@/types/user/res/GeneralUser";

export async function getUsers(page = 0): Promise<GeneralUser> {
  const response = await api.get<GeneralUser>("get-users-url>page=" + page);
  return response.data;
}
