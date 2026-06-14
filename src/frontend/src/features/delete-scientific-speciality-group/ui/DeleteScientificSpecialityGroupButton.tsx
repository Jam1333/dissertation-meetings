"use client";

import { Button, CircularProgress } from "@mui/material";
import { useTransition } from "react";
import { deleteScientificSpecialityGroupAction } from "../api/deleteScientificSpecialityGroupAction";
import { ScientificSpecialityGroup } from "@/entities";

interface DeleteScientificSpecialityGroupButton {
  scientificSpecialityGroup: ScientificSpecialityGroup;
}

export const DeleteScientificSpecialityGroupButton = ({
  scientificSpecialityGroup,
}: DeleteScientificSpecialityGroupButton) => {
  const [pending, startTransition] = useTransition();

  const handleClick = () => {
    startTransition(async () => {
      const problemDetails = await deleteScientificSpecialityGroupAction(
        scientificSpecialityGroup,
      );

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
      Удалить
    </Button>
  );
};
