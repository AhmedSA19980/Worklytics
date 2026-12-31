import { useMutation, useQueryClient } from "@tanstack/react-query";
import { logout } from "@/services/user/logout/logout.service";


export function useLogout() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: logout,

    onSettled: async () => {
      queryClient.clear();
    },
  });
}
