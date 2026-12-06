import { useMutation, useQueryClient } from "@tanstack/react-query";
import { updateUser } from "@/services/user/update-user.service";

export function useUpdateUser() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: updateUser,
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: ["users"],
      });
    },
  });
}
