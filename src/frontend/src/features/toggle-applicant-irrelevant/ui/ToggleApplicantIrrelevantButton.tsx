"use client";

import { Applicant } from "@/entities";
import { ActionButton } from "@/shared";
import { toggleApplicantIrrelevantAction } from "../api/toggleApplicantIrrelevantAction";

interface ToggleApplicantIrrelevantButtonProps {
  applicant: Applicant;
}

export const ToggleApplicantIrrelevantButton = ({
  applicant,
}: ToggleApplicantIrrelevantButtonProps) => {
  return (
    <ActionButton
      title="Переключить флаг неактуальности"
      action={() => toggleApplicantIrrelevantAction(applicant)}
      color="error"
    />
  );
};
