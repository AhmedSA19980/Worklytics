import { api } from "@/lib/axios";
import { assigningEmployeeToDep } from "@/types/employee/req/assigningemptodepartment";

export async function assigningEmployeeToDepartment(
  data: assigningEmployeeToDep,
): Promise<void> {
  const response = await api.post<void>(
    "pass-AssigningEmployeeToDep-url",
    data,
  );
  return response.data;
}
