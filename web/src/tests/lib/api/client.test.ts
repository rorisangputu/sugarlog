import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { ApiError, apiRequest } from "@/lib/api/client";

const fetchMock = vi.fn<typeof fetch>();

beforeEach(() => {
  fetchMock.mockReset();
  vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "https://api.example.test");
  vi.stubGlobal("fetch", fetchMock);
});

afterEach(() => {
  vi.unstubAllGlobals();
  vi.unstubAllEnvs();
});

describe("apiRequest", () => {
  it("returns JSON from a successful response", async () => {
    fetchMock.mockResolvedValue(
      new Response(JSON.stringify({ id: "reading-123" }), {
        status: 200,
        headers: { "Content-Type": "application/json" },
      }),
    );

    const result = await apiRequest<{ id: string }>("/readings");

    expect(result).toEqual({ id: "reading-123" });
    expect(fetchMock).toHaveBeenCalledWith(
      new URL("/readings", "https://api.example.test"),
      expect.objectContaining({
        cache: "no-store",
        headers: expect.any(Headers),
      }),
    );
  });

  it("converts a Problem Details response into ApiError", async () => {
    fetchMock.mockResolvedValue(
      new Response(
        JSON.stringify({
          title: "Validation failed",
          status: 400,
          detail: "The reading value is invalid.",
        }),
        {
          status: 400,
          headers: { "Content-Type": "application/problem+json" },
        },
      ),
    );

    const request = apiRequest("/readings");

    await expect(request).rejects.toBeInstanceOf(ApiError);
    await expect(request).rejects.toMatchObject({
      status: 400,
      problem: {
        title: "Validation failed",
        detail: "The reading value is invalid.",
      },
    });
  });

  it("fails clearly when the API base URL is missing", async () => {
    vi.stubEnv("NEXT_PUBLIC_API_BASE_URL", "");

    await expect(apiRequest("/readings")).rejects.toThrow(
      "NEXT_PUBLIC_API_BASE_URL is not configured.",
    );

    expect(fetchMock).not.toHaveBeenCalled();
  });
});
