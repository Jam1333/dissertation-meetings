"use client";

import { Button, CircularProgress } from "@mui/material";
import { ProblemDetails } from "../model/error";
import { useTransition } from "react";

interface ActionButtonProps {
  title: string;
  color:
    | "inherit"
    | "primary"
    | "secondary"
    | "success"
    | "error"
    | "info"
    | "warning";
  action: () => Promise<ProblemDetails | null>;
}

export const ActionButton = ({ title, color, action }: ActionButtonProps) => {
  const [penging, startTransition] = useTransition();

  const handleClick = () => {
    startTransition(async () => {
      const problemDetails = await action();

      if (problemDetails) {
        alert(problemDetails.messages?.at(0) ?? problemDetails.title);
      }
    });
  };

  if (penging) {
    return <CircularProgress />;
  }

  return (
    <Button variant="contained" color={color} onClick={handleClick}>
      {title}
    </Button>
  );
};
