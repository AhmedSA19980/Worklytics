import { useMutation, useQueryClient } from "@tanstack/react-query";
import { login } from "@/services/user/login/login.service";



export function useLogin() {
 
    const queryClient = useQueryClient();
  return useMutation({
    mutationFn: login,

    //prevents data fetched under a previous user session from being treated as current.
    onSuccess: async () => {
      await queryClient.invalidateQueries();
    },
  });
}
