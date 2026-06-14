"use client";

import { Button, CircularProgress } from "@mui/material";
import { useTransition } from "react";
import { deleteScienceFieldAction } from "../api/deleteScienceFieldAction";
import { alertProblemDetails } from "@/shared";

interface DeleteScienceFieldButtonProps {
  id: string;
}

export const DeleteScienceFieldButton = ({
  id,
}: DeleteScienceFieldButtonProps) => {
  const [pending, startTransition] = useTransition();

  const handleClick = () => {
    startTransition(async () => {
      const problemDetails = await deleteScienceFieldAction(id);

      if (problemDetails) {
        alertProblemDetails(problemDetails);
      }
    });
  };

  if (pending) {
    return <CircularProgress />;
  }

  return (
    <Button variant="contained" color="error" onClick={handleClick}>
      Удалить
    </Button>
  );
};
