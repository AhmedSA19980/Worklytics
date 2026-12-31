import { RefreshTokenRes } from "@/types/auth/res/refreshtoken";

// Check that the backend returned both required tokens.
export function isValidTokenResponse(data: unknown): data is RefreshTokenRes {
  if (!data || typeof data !== "object") return false;

  const tokens = data as Record<string, unknown>;

  return (
    typeof tokens.accessToken === "string" &&
    tokens.accessToken.length > 0 &&
    typeof tokens.refreshToken === "string" &&
    tokens.refreshToken.length > 0
  );
}