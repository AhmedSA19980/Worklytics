import { AssigningEmployeeToDepartment } from "@/services/employee/assigning-emp-to-department.service";
import { useMutation, useQueryClient } from "@tanstack/react-query";

export function UseAssignEmployeeToDepartment() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: AssigningEmployeeToDepartment,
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
