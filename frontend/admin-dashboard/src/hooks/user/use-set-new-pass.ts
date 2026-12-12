import { useMutation, useQueryClient } from "@tanstack/react-query";
import { updateUser } from "@/services/user/update-user.service";
import { setNewPassword } from "@/services/user/set-new-pass";

export function usesetNewPassword() {
  
  const queryClient = useQueryClient();
  return useMutation({
    mutationKey: ["user", "change-password"],
    mutationFn: setNewPassword,
    retry: false,
  });
}
