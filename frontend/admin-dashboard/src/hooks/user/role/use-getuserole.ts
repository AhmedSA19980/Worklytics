import { useQuery } from "@tanstack/react-query";
import { GetUserRole } from "@/services/user/role/getuserole";
import { getUserRoleReq } from "@/types/user/role/req/userole";

export function useGetUserRole(userRoleId: getUserRoleReq | undefined) {
  return useQuery({
    queryKey: ["user-role", userRoleId],
    queryFn: () => GetUserRole(userRoleId!),
    enabled: userRoleId !== undefined && userRoleId.userRoleId > 0,
    retry: false,
  });
}
