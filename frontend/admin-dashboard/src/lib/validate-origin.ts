import { NextRequest } from "next/server";


// Validate the browser origin before allowing state-changing requests.
  

export const APP_ORIGIN = process.env.APP_ORIGIN;
  
  export function isSameOrigin(request: NextRequest): boolean {
    if (!APP_ORIGIN) return false;

    const origin = request.headers.get("origin");

    if (!origin) return false;

    try {
      return new URL(origin).origin === new URL(APP_ORIGIN).origin;
    } catch {
      return false;
    }
  }