import { useQuery } from "@tanstack/react-query";
import { GetUserByUsername } from "@/services/user/get-user-by-username.service";
import { UserNameReq } from "@/types/user/req/username";

export function useGetUserByUsername(username:UserNameReq) {
  return useQuery({
    queryKey: ["user-name", username.userName],
    queryFn: ()=>{
        //GetUserByUsername
        if(!username.userName) throw new Error("username is required !")
        return GetUserByUsername(username);
    } ,
    enabled: username.userName !== undefined ,
    retry: false,
  });
}
