import { useMutation, useQueryClient } from "@tanstack/react-query";
import { generateAndAssignEmployeeNumber } from "@/services/employee/generate-and-assign-employee-number.service";

export function useGenerateAndAssignEmployeeNumber() {
  
   const queryClient = useQueryClient();

  return useMutation({
    mutationFn: generateAndAssignEmployeeNumber,


    onSuccess: async (_, variables) => {
      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: ["employee", variables.employeeId],
        }),
        queryClient.invalidateQueries({
          queryKey: ["employees"],
        }),
      ]);
    },
  });
}
