
import { updateUserSchema } from "@/schemas/user/updateuser";
import z from "zod";

export type UpdateUserFormData = z.infer<typeof updateUserSchema>

