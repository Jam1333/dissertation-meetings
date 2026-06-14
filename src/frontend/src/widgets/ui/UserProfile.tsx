"use client";

import { User, UserCard } from "@/entities";
import { LogoutButton } from "@/features";
import { useSession } from "next-auth/react";
import { useMemo } from "react";

export const UserProfile = () => {
  const { data: session } = useSession();

  const user = useMemo(() => {
    return { name: session?.user?.name ?? "", email: session?.user?.email ?? "" } as User;
  }, [session]);

  return (
    <>
      <UserCard user={user}>
        <LogoutButton />
      </UserCard>
    </>
  );
};
