"use client";

import { ApplicantDocument } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteApplicantDocumentAction } from "../api/deleteApplicantDocumentAction";

interface DeleteApplicantDocumentButtonProps {
  applicantDocument: ApplicantDocument;
}

export const DeleteApplicantDocumentButton = ({
  applicantDocument,
}: DeleteApplicantDocumentButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteApplicantDocumentAction(applicantDocument)}
      color="error"
    />
  );
};
