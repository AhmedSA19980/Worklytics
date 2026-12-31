import z from "zod";
import { email  } from "../validators/email";
import { alphaNummbericMin6 } from "../validators/num";
import { alphaMin3 } from "../validators/string";



export const updateUserSchema = z.object({
    firstname: alphaMin3,
    secondname:alphaMin3,
    username:alphaNummbericMin6,
    email:email,
    imageProfile: z.url().nullable().optional()
});
