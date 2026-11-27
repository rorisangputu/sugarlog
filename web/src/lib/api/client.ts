export type ApiProblemDetails = {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  instance?: string;
  errors?: Record<string, string[]>;
};

export class ApiError extends Error {
  constructor(
    public readonly status: number,
    public readonly problem: ApiProblemDetails,
  ) {
    super(problem.detail ?? problem.title ?? `Request failed (${status})`);
    this.name = "ApiError";
  }
}

function isProblemDetails(value: unknown): value is ApiProblemDetails {
  return typeof value === "object" && value !== null;
}

export async function apiRequest<T>(
  path: string,
  init: RequestInit = {},
): Promise<T> {
  const baseUrl = process.env.NEXT_PUBLIC_API_BASE_URL;

  if (!baseUrl) {
    throw new Error("NEXT_PUBLIC_API_BASE_URL is not configured.");
  }

  const url = new URL(path, baseUrl);
  const headers = new Headers(init.headers);

  headers.set("Accept", "application/json, application/problem+json");

  if (init.body && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  const response = await fetch(url, {
    ...init,
    headers,
    cache: init.cache ?? "no-store",
  });

  if (response.status === 204) {
    return undefined as T;
  }

  const contentType = response.headers.get("content-type") ?? "";
  const body: unknown = contentType.includes("json")
    ? await response.json().catch(() => undefined)
    : undefined;

  if (!response.ok) {
    const problem = isProblemDetails(body)
      ? body
      : { status: response.status, title: response.statusText };

    throw new ApiError(response.status, problem);
  }

  return body as T;
}
