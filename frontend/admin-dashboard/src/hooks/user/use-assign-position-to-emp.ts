import { useMutation, useQueryClient } from "@tanstack/react-query";
import { assignPositionToEmp } from "@/services/user/assign-position-to-emp.service";

export function useAssignPositionToEmp() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: assignPositionToEmp,
    onSuccess: async (_, variables) => {
      queryClient.invalidateQueries({
        queryKey: ["employee", variables.empId],
      });
    },
  });
}
