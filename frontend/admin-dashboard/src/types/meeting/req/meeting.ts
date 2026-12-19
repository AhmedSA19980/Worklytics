import { User } from "@/types/user/user";

export type MeetingReq = {
  
  name: string;
  description:string ;
  appointmentDate:Date ;
  users: User[];

};