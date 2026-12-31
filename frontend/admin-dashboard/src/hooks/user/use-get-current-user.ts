import { useQuery } from "@tanstack/react-query";
import { getCurrentUser } from "@/services/user/get-current-user.service";

export function useCurrentUser() {
  return useQuery({
    queryKey: ["auth", "me"],
    queryFn: getCurrentUser,
    retry: false,
  });
}
