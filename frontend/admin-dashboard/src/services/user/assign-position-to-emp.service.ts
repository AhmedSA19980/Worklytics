import { api } from "@/lib/axios";
import { AssigningPositionToEmpReq } from "@/types/user/req/assigningpositiontoemp";

export async function assignPositionToEmp(data: AssigningPositionToEmpReq) {
  const response = await api.post("pass-assigninpos-url", data);
  return response.data;
}
