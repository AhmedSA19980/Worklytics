import { NextRequest, NextResponse } from "next/server";
import { SetAuthCookies } from "@/lib/auth-cookies";
import { LoginFormReq } from "@/types/user/login/req/loginform";
import { LoginResponse } from "@/types/user/login/res/login-bff-res";

export const runtime = "nodejs";

export async function POST(request: NextRequest) {
  try {
    const { identifier, password }: LoginFormReq = await request.json();

    if (
     typeof identifier !== "string" ||
     typeof password !== "string" ||
      !identifier.trim() ||
      !password
    ) {
      return NextResponse.json(
        { message: "Username || Email and password are required." },
        { status: 400 },
      );
    }

    const backendUrl = process.env.BACKEND_API_URL;

    if (!backendUrl) {
      return NextResponse.json(
        { message: "Authentication service is not configured." },
        { status: 500 },
      );
    }

    //* why we use fetch instead of axios?
    const backendResponse = await fetch(`${backendUrl}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ identifier, password }),
      cache: "no-store",
    });

    const result = await backendResponse.json().catch(() => null);

    if (!backendResponse.ok) {
      return NextResponse.json(
        { message: result?.message ?? "Login failed." },
        { status: backendResponse.status },
      );
    }

    const tokens = result as LoginResponse;

    if (!tokens.accessToken || !tokens.refreshToken) {
      return NextResponse.json(
        { message: "Invalid authentication response." },
        { status: 502 },
      );
    }

    const response = NextResponse.json({
      user: tokens.user ?? null,
    });
    SetAuthCookies(response, {
      accessToken: tokens.accessToken,
      refreshToken: tokens.refreshToken,
    });
    return response;
  } catch {
    return NextResponse.json(
      { message: "Unable to reach the authentication service." },
      { status: 502 },
    );
  }
}
