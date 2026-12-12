import { useMutation, useQueryClient } from "@tanstack/react-query";
import { setNewPassword } from "@/services/user/set-new-pass";

export function useSetNewPassword() {
  
  return useMutation({
    mutationKey: ["user", "change-password"],
    mutationFn: setNewPassword,
    retry: false,
  });
}
