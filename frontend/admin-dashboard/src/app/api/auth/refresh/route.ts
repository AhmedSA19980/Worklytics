import { NextRequest, NextResponse } from "next/server";
import {
  REFRESH_COOKIE,
  SetAuthCookies,
  clearAuthCookies,
} from "@/lib/auth-cookies";
import { isSameOrigin } from "@/lib/validate-origin";
import { isValidTokenResponse } from "@/lib/validate-refreshtoken-res";


export async function POST(request: NextRequest) {
  // Verify that the request comes from the trusted frontend.
  // Reject cross-origin refresh requests.
  if (!isSameOrigin(request)) {
    return NextResponse.json(
      { message: "Forbidden request origin." },
      { status: 403 },
    );
  }

  const refreshToken = request.cookies.get(REFRESH_COOKIE)?.value;
  if (!refreshToken) {
    const response = NextResponse.json(
      { message: "Session expired. Please log in again." },
      { status: 401 },
    );

    clearAuthCookies(response);
    return response;
  }

  const backendUrl = process.env.BACKEND_API_URL;

  if (!backendUrl) {
    return NextResponse.json(
      { message: "Authentication service is not configured." },
      { status: 500 },
    );
  }

  try {
    const baseUrl = new URL(backendUrl);

    if (!["http:", "https:"].includes(baseUrl.protocol)) {
      throw new Error("Invalid backend protocol.");
    }

    const backendResponse = await fetch(
      `${baseUrl.toString().replace(/\/$/, "")}/api/auth/refresh`,
      {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({ refreshToken }),
        cache: "no-store",
        redirect: "manual",
        signal: AbortSignal.timeout(30_000),
      },
    );
    // Invalid or expired refresh tokens cannot maintain a session.
    if (
      backendResponse.status === 400 ||
      backendResponse.status === 401 ||
      backendResponse.status === 403
    ) {
      const response = NextResponse.json(
        { message: "Session expired. Please log in again." },
        { status: 401 },
      );

      clearAuthCookies(response);
      return response;
    }

    if (!backendResponse.ok) {
      return NextResponse.json(
        { message: "Unable to refresh your session." },
        { status: 502 },
      );
    }

    const tokens: unknown = await backendResponse.json();

    // Reject malformed successful responses.
    if (!isValidTokenResponse(tokens)) {
      return NextResponse.json(
        { message: "Invalid authentication response." },
        { status: 502 },
      );
    }
    // Rotate both authentication cookies.

    const response = NextResponse.json(
      { success: true },
      {
        headers: {
          "Cache-Control": "no-store",
        },
      },
    );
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
