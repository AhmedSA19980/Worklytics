import { useMutation, useQueryClient } from "@tanstack/react-query";
import { assigningManagerToEmpolyee } from "@/services/user/assigning-manager-to-emp.service";

export function useAssigningManagerToEmpolyee() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: assigningManagerToEmpolyee,
    onSuccess: async (_, variables) => {
      queryClient.invalidateQueries({
        queryKey: ["employee", variables.empId],
      });
    },
  });
}
