import { useMutation } from "@tanstack/react-query";
import { createMeeting } from "@/services/meeting/create-meeting.service";

export function useCreateMeeting() {
  return useMutation({
    mutationFn: createMeeting,
  });
}
