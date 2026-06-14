"use client";

import { Button, CircularProgress } from "@mui/material";
import { useTransition } from "react";
import { toggleScienceFieldIrrelevantAction } from "../api/toggleScienceFieldIrrelevantAction";

interface ToggleScienceFieldIrrelevantButtonProps {
  id: string;
}

export const ToggleScienceFieldIrrelevantButton = ({
  id,
}: ToggleScienceFieldIrrelevantButtonProps) => {
  const [pending, startTransition] = useTransition();

  const handleClick = () => {
    startTransition(async () => {
      const problemDetails = await toggleScienceFieldIrrelevantAction(id);

      if (problemDetails) {
        alert(problemDetails.detail);
      }
    });
  };

  if (pending) {
    return <CircularProgress />;
  }

  return (
    <Button variant="contained" color="error" onClick={handleClick}>
      Переключить флаг неактуальности
    </Button>
  );
};
