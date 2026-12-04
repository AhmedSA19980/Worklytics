import { api } from "@/lib/axios";
import { GenerateEmployeeNumberReq  } from "@/types/employee/req/generateandassignemployeenumber";
import { GenerateEmployeeNumberRes } from "@/types/employee/res/generateandassignemployeenumber";

export async function generateAndAssignEmployeeNumber(
  empId: GenerateEmployeeNumberReq,
): Promise<GenerateEmployeeNumberRes> {
  const response = await api.post<GenerateEmployeeNumberRes>("pass-assigningempnon-url", empId);
  return response.data;
}
