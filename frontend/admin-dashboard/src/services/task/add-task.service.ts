import { api } from "@/lib/axios";
import { TaskReq } from "@/types/task/req/task";
import { TaskRes } from "@/types/task/res/task";

export async function addTask(data: TaskReq): Promise<TaskRes> {
  const response = await api.post<TaskRes>("pass-duty-url", data);
  return response.data;
}
