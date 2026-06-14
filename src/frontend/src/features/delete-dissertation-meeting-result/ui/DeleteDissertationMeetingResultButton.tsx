"use client";

import { DissertationMeetingResult } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteDissertationMeetingResultAction } from "../api/deleteDissertationMeetingResultAction";

interface DeleteDissertationMeetingResultProps {
  dissertationMeetingResult: DissertationMeetingResult;
}

export const DeleteDissertationMeetingResult = ({
  dissertationMeetingResult,
}: DeleteDissertationMeetingResultProps) => {
  return (
    <ActionButton
      title="Удалить результат"
      action={() =>
        deleteDissertationMeetingResultAction(dissertationMeetingResult)
      }
      color="error"
    />
  );
};
