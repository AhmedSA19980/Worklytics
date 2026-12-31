import { NextRequest } from "next/server";

export  const MAX_REQUEST_SIZE = 1 * 1024 * 1024; // 1 MB

  // Read the body incrementally without exceeding the configured limit.
export  async function readLimitedBody(request: NextRequest): Promise<ArrayBuffer> {
    const contentLength = request.headers.get("content-length");

    if (
      contentLength &&
      (!/^\d+$/.test(contentLength) || Number(contentLength) > MAX_REQUEST_SIZE)
    )
      throw new Error("REQUEST_TOO_LARGE");

    if (!request.body) {
      return new ArrayBuffer(0);
    }

    const reader = request.body.getReader();
    const chunks: Uint8Array[] = [];
    let totalSize = 0;

    try {
      while (true) {
        const { done, value } = await reader.read();

        if (done) break;

        totalSize += value.byteLength;

        if (totalSize > MAX_REQUEST_SIZE) {
          await reader.cancel();
          throw new Error("REQUEST_TOO_LARGE");
        }

        chunks.push(value);
      }
    } finally {
      reader.releaseLock();
    }

    const result = new Uint8Array(totalSize);
    let offset = 0;

    for (const chunk of chunks) {
      result.set(chunk, offset);
      offset += chunk.byteLength;
    }
    return result.buffer;
  }
