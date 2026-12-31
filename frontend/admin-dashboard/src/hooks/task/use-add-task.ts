import { useMutation, useQueryClient } from "@tanstack/react-query";
import { addTask } from "@/services/task/add-task.service";

export function useAddTask() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: addTask,
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: ["tasks"],
      });
    },
  });
}
