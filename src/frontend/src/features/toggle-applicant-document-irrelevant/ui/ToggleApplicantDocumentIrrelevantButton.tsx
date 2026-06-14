"use client";

import { ApplicantDocument } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleApplicantDocumentIrrelevantAction } from "../api/toggleApplicantDocumentIrrelevant";

interface ToggleApplicantDocumentIrrelevantButtonProps {
  applicantDocument: ApplicantDocument;
}

export const ToggleApplicantDocumentIrrelevantButton = ({
  applicantDocument,
}: ToggleApplicantDocumentIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleApplicantDocumentIrrelevantAction(applicantDocument)}
      color="error"
    />
  );
};
