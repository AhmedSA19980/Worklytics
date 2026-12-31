import { assigningEmployeeToDepartment } from "@/services/employee/assigning-emp-to-department.service";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function useAssignEmployeeToDepartment() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: assigningEmployeeToDepartment,
    onSuccess: async (_, variables) => {
      await Promise.all([
        queryClient.invalidateQueries({
          queryKey: ["employee", variables.empId],
        }),
        queryClient.invalidateQueries({
          queryKey: ["department", variables.departmentId],
        }),
      ]);
    },
  });
}
