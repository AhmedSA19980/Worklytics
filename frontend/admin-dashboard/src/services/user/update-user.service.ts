import { api } from "@/lib/axios";
import { UpdateUserFormData } from "@/types/user/updateuserform";

export async function updateUser(data: UpdateUserFormData) : Promise<boolean> {
  const response = await api.patch<boolean>("/User/UpdateUserl", data);
  return response.data;
}
