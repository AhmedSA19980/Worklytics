import { api } from "@/lib/axios";
import { AssigningManagerToEmployeeReq } from "@/types/user/req/assigningmanagertoemp";

export async function assigningManagerToEmpolyee(
  data: AssigningManagerToEmployeeReq,
) {
  const response = await api.post("pass-assigningmanagertoemp -url", data);
  return response.data;
}
