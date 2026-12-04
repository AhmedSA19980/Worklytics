import { api } from "@/lib/axios";
import { PositionReq } from "@/types/position/req/position";
import { PositionRes } from "@/types/position/res/position";

export async function CreatePosition(data: PositionReq): Promise<PositionRes> {
  const response = await api.post<PositionRes>("create-position", data);
  return response.data;
}
