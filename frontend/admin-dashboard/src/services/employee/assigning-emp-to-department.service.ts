import { api } from "@/lib/axios";
import { AssigningEmployeeToDepReq } from "@/types/employee/req/assigningemptodepartment";

export async function assigningEmployeeToDepartment(
  data: AssigningEmployeeToDepReq,
): Promise<void> {
  const response = await api.post<void>(
    "pass-AssigningEmployeeToDep-url",
    data,
  );
  return response.data;
}
