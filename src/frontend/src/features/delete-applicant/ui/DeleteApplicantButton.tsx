"use client";

import { Applicant } from "@/entities";
import { ActionButton } from "@/shared";
import { deleteApplicantAction } from "../api/deleteApplicantAction";

interface DeleteApplicantButtonProps {
  applicant: Applicant;
}

export const DeleteApplicantButton = ({
  applicant,
}: DeleteApplicantButtonProps) => {
  return (
    <ActionButton
      title="Удалить"
      action={() => deleteApplicantAction(applicant)}
      color="error"
    />
  );
};
