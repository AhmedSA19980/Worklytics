import { NextRequest, NextResponse } from "next/server";
import { REFRESH_COOKIE, clearAuthCookies } from "@/lib/auth-cookies";




export async function POST(request: NextRequest) {
  const refreshToken = request.cookies.get(REFRESH_COOKIE)?.value;

  try {
    if (refreshToken) {
      const backendUrl = process.env.BACKEND_API_URL;

      if (!backendUrl) {
        throw new Error("API is not configured.");
      }

      const backendResponse = await fetch(`${backendUrl}/api/auth/logout`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ refreshToken }),
        cache: "no-store",
      });

      if (!backendResponse.ok) {
        // Don't silently report that server-side revocation succeeded.
        const response = NextResponse.json(
          { message: "Server-side revocation could not be confirmed." },
          { status: 502 },
        );

        clearAuthCookies(response);
        return response;
      }
      const response = NextResponse.json({ success: true });

      clearAuthCookies(response);
      return response;
    }
  } catch {
    // The client session is cleared, but backend revocation may be pending.
    const response = NextResponse.json(
      {
        success: false,
        message:
          "Local session cleared; server-side revocation could not be confirmed.",
      },
      { status: 502 },
    );

    clearAuthCookies(response);
    return response;
  }
}