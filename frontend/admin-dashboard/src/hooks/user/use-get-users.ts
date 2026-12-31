import {
  keepPreviousData,
  useQuery,
  useQueryClient,
} from "@tanstack/react-query";
import { getUsers } from "@/services/user/get-users.service";

export function useGetUsers(page: number) {
  // don't forget to  impelement pagination

  return useQuery({
    queryKey: ["users", page],
    queryFn: () => getUsers(page),
    placeholderData: keepPreviousData,
    retry: false,
  });
}
