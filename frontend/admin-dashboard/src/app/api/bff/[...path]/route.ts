import { NextRequest, NextResponse } from "next/server";
import { ACCESS_COOKIE } from "@/lib/auth-cookies";
import { Context } from "@/types/context";
import { isSameOrigin } from "@/lib/validate-origin";
import { readLimitedBody } from "@/lib/validate-payload-limit";
import { isAllowedRoute } from "@/lib/route-allowlist";


 

const MUTATION_METHODS = new Set(["POST", "PUT", "PATCH", "DELETE"]);


async function proxyRequest(request: NextRequest, context: Context) {
  const method = request.method;

  // Protect cookie-authenticated mutations against CSRF.
  if (MUTATION_METHODS.has(method) && !isSameOrigin(request)) {
    return NextResponse.json(
      { message: "Forbidden request origin." },
      { status: 403 },
    );
  }
  // Require an authenticated access token.
  const accessToken = request.cookies.get(ACCESS_COOKIE)?.value;

  if (!accessToken) {
    return NextResponse.json(
      { message: "Authentication required." },
      { status: 401 },
    );
  }

  const { path } = await context.params;
  
  //a security checkpoint that prevents malformed or suspicious path segments before constructing your backend API URL
  if(!path?.length || path.some(
      (segment) =>
        !segment ||
        segment === "." ||
        segment === ".." ||
        segment.includes("/") ||
        segment.includes("\\")
      )){
        return NextResponse.json(
          { message:"Invalid API path."},
          {status: 400}
        );
      }

       const backendPath = path.join("/");

       // Prevent the proxy from becoming an unrestricted backend gateway.
       if (!isAllowedRoute(backendPath, method)) {
         return NextResponse.json(
           { message: "Endpoint not allowed." },
           { status: 403 },
         );
       }
  
  const backendUrl = process.env.BACKEND_API_URL;

  if (!backendUrl) {
    return NextResponse.json(
      { message: "API is not configured." },
      { status: 500 },
    );
  }


  try{
    //*Important security note: encodeURIComponent() prevents path segments from
    //*introducing URL separators, but it does not replace your route allowlist.
    //**Also, HTTP should generally be restricted to local development; use HTTPS in production.

    const baseUrl = new URL(backendUrl);
    // Only communicate with configured HTTP(S) backend origins.
    if (!["http:", "https:"].includes(baseUrl.protocol)) {
      throw new Error("Invalid backend protocol.");
    }

    const target = new URL(
      `${backendUrl.replace(/\/$/, "")}/${path.map(encodeURIComponent).join("/")}`,
    );

    // Preserve query parameters without allowing arbitrary host changes.
    //s lets you forward query parameters to your ASP.NET Core backend, such as pagination, filtering, and searching.
    request.nextUrl.searchParams.forEach((value, key) => {
      target.searchParams.append(key, value);
    });

    const headers = new Headers();
    // Keep the access token on the server.
    headers.set("Authorization", `Bearer ${accessToken}`);

    let body: ArrayBuffer | undefined;

    if (!["GET", "HEAD"].includes(method)) {
      const contentType = request.headers.get("content-type");

      // This proxy accepts JSON payloads only.
      //* only JSON request bodies are forwarded to backend(asp core.net api)
      //* This regular expression accepts:
      //* application/json
      //* application/json  charset = utf - 8
      //* application/problem+json;
      if (
        contentType &&
        !/^application\/(?:json|[\w.+-]+\+json)(?:\s*;|$)/i.test(contentType)
      ) {
        return NextResponse.json(
          { message: "Unsupported content type." },
          { status: 415 },
        );
      }

      body = await readLimitedBody(request);

      
      if (body.byteLength > 0) {
        headers.set("Content-Type", contentType ?? "application/json");
      }
    }

    const backendResponse = await fetch(target, {
      method: request.method,
      headers,
      body,
      cache: "no-cache",
      redirect: "manual",
    });

    //* consider requiring Content-Type for non-empty bodies rather than silently assuming JSON when the header is missing.
    //* Also, this checks the declared media type, not whether the body contains valid JSON; actual JSON parsing/validation is a separate responsibility.

    // Forward only explicitly approved response headers.
    const responseHeaders = new Headers();

    const allowedResponseHeaders = ["content-type", "content-disposition"];

    for (const header of allowedResponseHeaders) {
      const value = backendResponse.headers.get(header);

      if (value) {
        responseHeaders.set(header, value);
      }
    }

    // Prevent browser caching and MIME sniffing.
    responseHeaders.set("Cache-Control", "no-store");
    responseHeaders.set("X-Content-Type-Options", "nosniff");

    // Do not forward backend redirects or their Location headers.
    if (backendResponse.status >= 300 && backendResponse.status < 400) {
      return NextResponse.json(
        { message: "Unexpected backend redirect." },
        { status: 502 },
      );
    }

    const responseBody =
      method === "HEAD" || [204, 205, 304].includes(backendResponse.status)
        ? null
        : backendResponse.body;

    return new NextResponse(responseBody, {
      status: backendResponse.status,
      headers: responseHeaders,
    });
  } catch(error) {

    if (
      error instanceof Error &&
      error.message === "REQUEST_TOO_LARGE"
    ) {
      return NextResponse.json(
        { message: "Request body is too large." },
        { status: 413 }
      );
    }
    
    return NextResponse.json(
      { message: "Unable to reach the API." },
      { status: 502 },
    );
  }
  
}

export const GET = proxyRequest;
export const POST = proxyRequest;
export const PUT = proxyRequest;
export const PATCH = proxyRequest;
export const DELETE = proxyRequest;