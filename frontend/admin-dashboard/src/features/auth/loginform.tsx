"use client";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import {
  Card,
  CardAction,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { useRouter } from "next/router";
import { Label } from "@/components/ui/label";
import { LoginSchema } from "@/schemas/auth";
import { zodResolver } from "@hookform/resolvers/zod";
import { FieldErrors, useForm } from "react-hook-form";
import Link from "next/link";
import { useLogin } from "@/hooks/user/login/use-login";
import axios from "axios";
import { useState } from "react";
import { LoginFormReq } from "@/types/user/login/req/loginform";

export default function LoginForm() {
  const [serverError, setServerError] = useState("");
  const LoginMutation = useLogin();
  const router = useRouter();
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginFormReq>({
    resolver: zodResolver(LoginSchema),
    mode: "onSubmit",
  });

  const onSubmit = async (data: LoginFormReq) => {
    setServerError("");
    try {
      await LoginMutation.mutateAsync(data);
      router.replace("/dashboard");
      router.reload();
    } catch (error: unknown) {
      if (axios.isAxiosError(error)) {
        const status = error.response?.status;

        if (status === 401) {
          setServerError("Invalid username or password.");
        } else if (status === 429) {
          setServerError("Too many attempts. Please try again later.");
        } else {
          setServerError(
            error.response?.data?.message ??
              "Unable to log in. Please try again.",
          );
        }
      } else {
        setServerError("An unexpected error occurred.");
      }
    }
    //console.log(data);
  };
  const onError = (errors: FieldErrors<LoginFormReq>) => {
    // console.log(errors);
  };

  return (
    <Card className="w-full max-w-sm">
      <CardHeader>
        <CardTitle>Login To your Account</CardTitle>
        <CardDescription>
          Enter your email | username and password below to login to your
          account
        </CardDescription>
        <CardAction>
          <Button className="text-lg" variant="link">
            <Link
              href="/signup"
              className="text-lg font-bold  text-slate-600 hover:text-blue-600"
            >
              Sign up
            </Link>
          </Button>
        </CardAction>
      </CardHeader>
      <CardContent>
        <form
          onSubmit={handleSubmit(onSubmit, onError)}
          method="POST"
          noValidate
        >
          <div className="flex flex-col gap-6">
            <div className="grid gap-2">
              <Label className="text-lg" htmlFor="identifier">
                Email | username
              </Label>
              <Input
                {...register("identifier")}
                className="text-lg font-semibold"
                id="identifier"
                type="text"
                placeholder="example@gmail.com | admin_123"
              ></Input>
              <p className="mt-1 font-bold text-sm text-red-700 text-shadow-2xs">
                {errors.identifier?.message}
              </p>
            </div>
            <div className="grid gap-2">
              <div className="flex items-center">
                <Label className="text-lg" htmlFor="password">
                  Password
                </Label>
                <Link
                  href="/sendingemail"
                  className="ml-auto inline-block text-sm underline-offset-4 hover:underline"
                >
                  Forgot your password?
                </Link>
              </div>
              <Input
                {...register("password")}
                className="text-lg font-semibold"
                id="password"
                type="password"
              />
              <p className="mt-1 font-bold text-sm text-red-700 text-shadow-2xs">
                {errors.password?.message}
              </p>
            </div>
          </div>
          <CardFooter className="flex-col gap-2">
            <Button type="submit" className="w-full">
              Login
            </Button>
            {/*<Button variant="outline" className="w-full">
                signup with Google
              </Button>*/}
          </CardFooter>
          {serverError && (
            <p role="alert" className="text-sm text-red-600">
              {serverError}
            </p>
          )}
        </form>
      </CardContent>
    </Card>
  );
}
