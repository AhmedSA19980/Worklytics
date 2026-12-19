import { api } from "@/lib/axios";
import { MeetingReq } from "@/types/meeting/req/meeting";
import { MeetingRes } from "@/types/meeting/res/meeting";

export async function createMeeting(data: MeetingReq): Promise<MeetingRes> {
  const response = await api.post<MeetingRes>("/creating-meeting", data);
  return response.data;
}
