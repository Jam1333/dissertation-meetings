"use client";

import { BaseForm } from "@/shared";
import { Input, TextField } from "@mui/material";
import { updateApplicantDocumentAction } from "../api/updateApplicantDocumentAction";
import { ApplicantDocument } from "@/entities";

interface UpdateApplicantDocumentFormProps {
  applicantDocument: ApplicantDocument;
}

export const UpdateApplicantDocumentForm = ({
  applicantDocument,
}: UpdateApplicantDocumentFormProps) => {
  return (
    <BaseForm
      title="Изменить документ соискателя"
      submitText="Изменить"
      action={updateApplicantDocumentAction}
    >
      <Input id="id" name="id" defaultValue={applicantDocument.id} hidden />
      <TextField
        margin="normal"
        required
        fullWidth
        id="document-name"
        label="Название документа"
        name="document-name"
        autoComplete="document-name"
        defaultValue={applicantDocument.documentName}
      />
    </BaseForm>
  );
};
