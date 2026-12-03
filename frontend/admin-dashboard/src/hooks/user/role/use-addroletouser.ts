import { useMutation, useQueryClient } from "@tanstack/react-query";

import { AddRoleToUser } from "@/services/user/role/addroletouser";

export function useAddRoleToUser() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: AddRoleToUser,

    onSuccess: async (data) => {
      await queryClient.invalidateQueries({
        //*Make sure the query key matches the one used by your role-fetching hook.
        queryKey: ["user-roles", data.userId],
      });
    },
  });
}
