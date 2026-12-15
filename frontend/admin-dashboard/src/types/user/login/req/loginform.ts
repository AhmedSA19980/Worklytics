import { LoginSchema } from "@/schemas/auth";
import z from "zod";

export type LoginFormReq = z.infer<typeof LoginSchema>;
