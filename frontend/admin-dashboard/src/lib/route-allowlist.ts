import { ALLOWED_ROUTES } from "./allowed-routes";

  // Ensure the requested endpoint and HTTP method are explicitly allowed.
  export function isAllowedRoute(path: string, method: string): boolean {
    return ALLOWED_ROUTES.some(
      (route) => route.method === method && route.pattern.test(path),
    );
  }

  