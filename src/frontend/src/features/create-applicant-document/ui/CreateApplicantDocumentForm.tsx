"use client";

import { BaseForm } from "@/shared";
import { Input, TextField } from "@mui/material";
import { createApplicantDocumentAction } from "../api/createApplicantDocumentAction";
import { Applicant } from "@/entities";

interface CreateApplicantDocumentFormProps {
  applicant: Applicant;
}

export const CreateApplicantDocumentForm = ({
  applicant,
}: CreateApplicantDocumentFormProps) => {
  return (
    <BaseForm
      title="Создать соискателя"
      submitText="Создать"
      action={createApplicantDocumentAction}
    >
      <Input
        id="applicant-id"
        name="applicant-id"
        defaultValue={applicant.id}
        hidden
      />
      <TextField
        margin="normal"
        required
        fullWidth
        id="applicant"
        label="Соискатель"
        name="applicant"
        autoComplete="applicant"
        defaultValue={applicant.researcher.fullName}
        disabled
      />
      <TextField
        margin="normal"
        required
        fullWidth
        id="document-name"
        label="Название документа"
        name="document-name"
        autoComplete="document-name"
      />
      <TextField
        type="file"
        margin="normal"
        required
        fullWidth
        id="file"
        name="file"
        autoComplete="file"
      />
    </BaseForm>
  );
};
