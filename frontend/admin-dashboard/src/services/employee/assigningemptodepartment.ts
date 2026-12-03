import { api } from "@/lib/axios";
import { assigningEmployeeToDep } from "@/types/employee/assigningemptodepartment";

export async function AssigningEmployeeToDepartment (
  data: assigningEmployeeToDep,
) : Promise<void>{
  const response = await api.post<void>("pass-AssigningEmployeeToDep -url", data);
  return response.data;
}
