import { authOptions } from "@/app";
import axios from "axios";
import { getServerSession, Session } from "next-auth";
import { getSession } from "next-auth/react";
import { redirect } from "next/navigation";

export const getAxiosInstance = async () => {
  let session: Session | null;
  let backendUrl: string | undefined;

  if (typeof window === "undefined") {
    session = await getServerSession(authOptions);
    backendUrl = process.env.BACKEND_URL;
  } else {
    session = await getSession();
    backendUrl = process.env.NEXT_PUBLIC_BACKEND_URL;
  }

  const jwtToken = session?.accessToken;

  const axiosInstance = axios.create({
    baseURL: backendUrl,
    headers: {
      Authorization: jwtToken && `Bearer ${jwtToken}`,
    },
  });

  axiosInstance.interceptors.response.use(
    (response) => response,
    (error) => {
      if (error.response?.status !== 401) {
        return Promise.reject(error);
      }

      if (typeof window === "undefined") {
        redirect("/api/auth/signin");
      } else {
        window.location.href = "/api/auth/signin";
      }

      return Promise.reject(error);
    }
  );

  return axiosInstance;
};
