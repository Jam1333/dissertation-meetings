"use client";

import { Button } from "@mui/material";
import { signOut } from "next-auth/react";

export const LogoutButton = () => {
  const handleClick = () => {
    signOut({ callbackUrl: "/" });
  };

  return (
    <Button variant="contained" color="error" onClick={handleClick}>
      Выйти
    </Button>
  );
};
