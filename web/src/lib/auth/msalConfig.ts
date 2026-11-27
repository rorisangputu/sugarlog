import type { Configuration } from "@azure/msal-browser";

const clientId = process.env.NEXT_PUBLIC_ENTRA_CLIENT_ID;
const tenantSubdomain = process.env.NEXT_PUBLIC_ENTRA_TENANT_SUBDOMAIN;
const tenantId = process.env.NEXT_PUBLIC_ENTRA_TENANT_ID;
const apiScope = process.env.NEXT_PUBLIC_ENTRA_API_SCOPE;

if (!clientId || !tenantSubdomain || !tenantId || !apiScope) {
  throw new Error(
    "Set the Entra client ID, tenant subdomain, tenant ID, and API scope in web/.env.local.",
  );
}

export const msalConfig: Configuration = {
  auth: {
    clientId,
    authority: `https://${tenantSubdomain}.ciamlogin.com/${tenantSubdomain}.onmicrosoft.com/`,
    knownAuthorities: [
      `${tenantSubdomain}.ciamlogin.com`,
      `${tenantId}.ciamlogin.com`,
    ],
    redirectUri: "http://localhost:3000",
    postLogoutRedirectUri: "http://localhost:3000",
  },
  cache: {
    cacheLocation: "sessionStorage",
  },
};

export const loginRequest = {
  scopes: [apiScope],
};
