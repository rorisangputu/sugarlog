"use client";

import { useMsal } from "@azure/msal-react";
import { loginRequest } from "@/lib/auth/msalConfig";
import { apiRequest } from "@/lib/api/client";

export function useAuthenticatedApiRequest() {
  const { instance, accounts } = useMsal();

  return async function authenticatedApiRequest<T>(
    path: string,
    init: RequestInit = {},
  ): Promise<T> {
    const account = instance.getActiveAccount() ?? accounts[0];

    if (!account) {
      throw new Error("Sign in before calling the API.");
    }

    const tokenResult = await instance.acquireTokenSilent({
      account,
      scopes: loginRequest.scopes,
    });

    const headers = new Headers(init.headers);
    headers.set("Authorization", `Bearer ${tokenResult.accessToken}`);

    return apiRequest<T>(path, {
      ...init,
      headers,
    });
  };
}
