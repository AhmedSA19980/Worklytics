import { NextRequest, NextResponse } from "next/server";
import {
  REFRESH_COOKIE,
  SetAuthCookies,
  clearAuthCookies,
} from "@/lib/auth-cookies";
import { success } from "zod";


export async function POST(request:NextRequest) {
    const refreshToken = request.cookies.get(REFRESH_COOKIE)?.value;
    if(!refreshToken){
        const response = NextResponse.json(
          { message: "Session expired. Please log in again." },
          { status: 401 },
        );

        clearAuthCookies(response);
        return response;
    }

    try {
      const backendUrl = process.env.BACKEND_API_URL;

      if (!backendUrl) {
        return NextResponse.json(
          { message: "Authentication service is not configured." },
          { status: 500 },
        );
      }

      const backendResponse = await fetch(`${backendUrl}/api/auth/resfresh`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ refreshToken }),
        cache: "no-store",
      });

      const tokens = await backendResponse.json().catch(() => null);
      if (!tokens.ok || !tokens?.accessToken || !tokens?.refreshToken) {
        const response = NextResponse.json(
          { message: "Session expired. Please log in again." },
          { status: 401 },
        );

        clearAuthCookies(response);
        return response;
      }

      const response = NextResponse.json({ success: true });
      SetAuthCookies(response, {
        accessToken: tokens.accessToken,
        refreshToken: tokens.refreshToken,
      });

      return response;
    } catch {
      // Keep cookies if the backend is temporarily unavailable.
      // A transient network failure is not proof the refresh token is invalid.
      return NextResponse.json(
        { message: "Unable to refresh your session." },
        { status: 502 },
      );
    }

}