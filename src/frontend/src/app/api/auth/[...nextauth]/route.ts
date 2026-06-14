import nextAuth, { AuthOptions } from "next-auth";
import { JWT } from "next-auth/jwt";
import Keycloak from "next-auth/providers/keycloak";

export const authOptions: AuthOptions = {
  secret: process.env.NEXTAUTH_SECRET,
  providers: [
    Keycloak({
      wellKnown: undefined,
      jwks_endpoint: process.env.JWK_SET_URI,
      clientId: process.env.AUTH_KEYCLOAK_ID!,
      clientSecret: process.env.AUTH_KEYCLOAK_SECRET!,
      issuer: process.env.AUTH_KEYCLOAK_ISSUER!,
      authorization: {
        params: { scope: "web_api_scope openid profile email" },
        url: `${process.env.AUTH_KEYCLOAK_ISSUER}/protocol/openid-connect/auth`,
      },
      token: `${process.env.KEYCLOAK_AUTH_SERVER_URL}/protocol/openid-connect/token`,
      userinfo: `${process.env.KEYCLOAK_AUTH_SERVER_URL}/protocol/openid-connect/userinfo`,
    }),
  ],
  callbacks: {
    session({ session, token }) {
      if (token.accessToken) {
        session.accessToken = token.accessToken as string;
      }

      session.user = { name: token.name, email: token.email };

      return session;
    },
    async jwt({ token, account, user }) {
      // Initial sign in
      if (account && user) {
        return {
          accessToken: account.access_token,
          refreshToken: account.refresh_token,
          accessTokenExpires: (account.expires_at ?? 0) * 1000,
          idToken: account.id_token,
          name: user.name,
          email: user.email,
        };
      }

      if (Date.now() < (token.accessTokenExpires as number)) {
        return token;
      }

      return await refreshAccessToken(token);
    },
  },
  events: {
    async signOut({ token }) {
      const issuerUrl = process.env.KEYCLOAK_AUTH_SERVER_URL;

      const logOutUrl = new URL(`${issuerUrl}/protocol/openid-connect/logout`);
      logOutUrl.searchParams.set("id_token_hint", token.idToken as string);

      try {
        await fetch(logOutUrl, { credentials: "include" });
      } catch (e) {
        console.log("Logout error", e);
      }
    },
  },
};

async function refreshAccessToken(token: JWT) {
  try {
    const response = await fetch(
      `${process.env.KEYCLOAK_AUTH_SERVER_URL}/protocol/openid-connect/token`,
      {
        method: "POST",
        headers: { "Content-Type": "application/x-www-form-urlencoded" },
        body: new URLSearchParams({
          client_id: process.env.AUTH_KEYCLOAK_ID!,
          client_secret: process.env.AUTH_KEYCLOAK_SECRET!,
          grant_type: "refresh_token",
          refresh_token: token.refreshToken as string,
        }),
      },
    );

    const refreshedTokens = await response.json();

    if (!response.ok) {
      throw refreshedTokens;
    }

    return {
      ...token,
      accessToken: refreshedTokens.access_token,
      accessTokenExpires: refreshedTokens.expires_in * 1000,
      refreshToken: refreshedTokens.refresh_token ?? token.refreshToken,
    };
  } catch (e) {
    console.error("Error refreshing access token", e);
    return {
      accessToken: undefined,
      refreshToken: undefined,
      error: "RefreshAccessTokenError",
    };
  }
}

const handler = nextAuth(authOptions);

export { handler as GET, handler as POST };
