import { useMutation, useQueryClient } from "@tanstack/react-query";
import { registerUser } from "@/services/auth.service";


export function useRegister(){
    const clientQuery = useQueryClient();
    return useMutation({
        mutationFn:registerUser,
        onSuccess:()=>{
            clientQuery.invalidateQueries({
                queryKey:["users"]
            })
        }
    })
}