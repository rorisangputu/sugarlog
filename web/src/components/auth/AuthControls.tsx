"use client";

import { useState } from "react";
import { InteractionStatus } from "@azure/msal-browser";
import { useIsAuthenticated, useMsal } from "@azure/msal-react";
import { loginRequest } from "@/lib/auth/msalConfig";

export function AuthControls() {
  const { instance, inProgress } = useMsal();
  const isAuthenticated = useIsAuthenticated();
  const [error, setError] = useState<string | null>(null);

  const isBusy = inProgress !== InteractionStatus.None;

  function signIn() {
    setError(null);

    void instance.loginRedirect(loginRequest).catch((error: unknown) => {
      console.error("MSAL loginRedirect failed:", error);
      setError(
        error instanceof Error ? error.message : "Unknown sign-in error.",
      );
    });
  }

  function signOut() {
    setError(null);

    void instance
      .logoutRedirect({
        postLogoutRedirectUri: "http://localhost:3000",
      })
      .catch(() => {
        setError("Sign-out could not be started. Please try again.");
      });
  }

  return (
    <div>
      {isAuthenticated ? (
        <button
          type="button"
          onClick={signOut}
          disabled={isBusy}
          className="min-h-11 rounded-lg border border-border px-4 py-2 font-semibold disabled:opacity-60"
        >
          Sign out
        </button>
      ) : (
        <button
          type="button"
          onClick={signIn}
          disabled={isBusy}
          className="min-h-11 rounded-lg bg-primary px-4 py-2 font-semibold text-primary-foreground disabled:opacity-60"
        >
          Sign in
        </button>
      )}

      {error && (
        <p role="alert" className="mt-2 text-sm">
          {error}
        </p>
      )}
    </div>
  );
}
