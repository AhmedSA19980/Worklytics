import { useQuery } from "@tanstack/react-query";
import { getUserRoles } from "@/services/user/get-user-roles.service";

export function useGetUserRoles(userId:number) {
  return useQuery({
    queryKey: ["user-roles", userId],
    queryFn: () => getUserRoles(userId),
    retry: false,
  });
}
