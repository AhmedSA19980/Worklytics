import { useQuery } from "@tanstack/react-query";
import { getUserByEmail } from "@/services/user/get-user-by-email.service";
import { EmailReq } from "@/types/user/req/email";
import { string } from "zod";

export function useGetUserByEmail( email : EmailReq) {
  return useQuery({
  
    queryKey: ["user-email", email.email],
    queryFn: () => {
      if (!email?.email) 
        throw new Error("Email is required");
      return getUserByEmail(email);
    },
    enabled: email.email.trim() !== undefined && email.email.length > 5 ,
    retry: false,
  });
}
