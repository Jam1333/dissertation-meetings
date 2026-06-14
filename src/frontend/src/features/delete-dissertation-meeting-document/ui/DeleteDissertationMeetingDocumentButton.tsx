"use client"

import { DissertationMeetingDocument } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteDissertationMeetingDocumentAction } from "../api/deleteDissertationMeetingDocumentAction";

interface DeleteDissertationMeetingDocumentButtonProps {
  dissertationMeetingDocument: DissertationMeetingDocument;
}

export const DeleteDissertationMeetingDocumentButton = ({
  dissertationMeetingDocument,
}: DeleteDissertationMeetingDocumentButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() =>
        deleteDissertationMeetingDocumentAction(dissertationMeetingDocument)
      }
      color="error"
    />
  );
};
