import { User } from "@/types/user/user";

export type MeetingRes = {
  id: number;
  name: string;
  description:string ;
  appointmentDate:Date ;
  isCompeleted:boolean;
   users: User[];
};