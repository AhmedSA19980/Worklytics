import { CreatePosition } from "@/services/position/createposition.service";
import { QueryClient, useMutation, useQueryClient ,QueryKey } from "@tanstack/react-query";

export function useCreatePosition(){
    const queryClient = useQueryClient();

    return useMutation({
      mutationFn: CreatePosition,
      onSuccess: async (_, variables) => {
        await Promise.all([
          queryClient.invalidateQueries({
            queryKey: ["positions"],
          }),

          queryClient.invalidateQueries({
            queryKey: ["department-positions", variables.departmentId],
          }),
        ]);
      },
    });
}