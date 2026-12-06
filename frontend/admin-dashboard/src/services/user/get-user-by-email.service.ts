import { api } from "@/lib/axios";
import { EmailReq } from "@/types/user/req/email";
import type { User } from "@/types/user/user";

export async function getUserByEmail(email: EmailReq): Promise<User> {
  const response = await api.get<User>("pass--url" , {
    params:{email:email.email}
  });
  return response.data;
}
