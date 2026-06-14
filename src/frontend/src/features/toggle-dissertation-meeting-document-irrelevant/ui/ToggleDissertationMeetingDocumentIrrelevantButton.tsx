"use client";

import { DissertationMeetingDocument } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleDissertationMeetingDocumentIrrelevantAction } from "../api/toggleDissertationMeetingDocumentIrrelevantAction";

interface ToggleDissertationMeetingDocumentIrrelevantButtonProps {
  dissertationMeetingDocument: DissertationMeetingDocument;
}

export const ToggleDissertationMeetingDocumentIrrelevantButton = ({
  dissertationMeetingDocument,
}: ToggleDissertationMeetingDocumentIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() =>
        toggleDissertationMeetingDocumentIrrelevantAction(
          dissertationMeetingDocument,
        )
      }
      color="error"
    />
  );
};
