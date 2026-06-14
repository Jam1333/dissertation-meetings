import type { Metadata } from "next";
import "./globals.css";
import Providers from "./providers";
import { Header } from "@/widgets";
import { Stack } from "@mui/material";

export const metadata: Metadata = {
  title: "Dissertation Meetings",
  description: "Dissertation meetings application",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body
        className={"antialiased"}
        style={{ maxWidth: "100vw" }}
        suppressHydrationWarning
      >
        <Providers>
          <Header>
            <Stack
              direction={"column"}
              justifyContent={"center"}
              alignItems={"center"}
              spacing={4}
            >
              {children}
            </Stack>
          </Header>
        </Providers>
      </body>
    </html>
  );
}
