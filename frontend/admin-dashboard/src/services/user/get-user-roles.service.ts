import { api } from "@/lib/axios";

export async function getUserRoles(userId: number): Promise<string[]> {
  const response = await api.get(`get-userId-url\ ${userId}`);
  return response.data;
}
