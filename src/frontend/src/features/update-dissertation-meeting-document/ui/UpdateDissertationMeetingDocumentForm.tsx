"use client";

import { Input, TextField } from "@mui/material";
import { updateDissertationMeetingDocumentAction } from "../api/updateDissertationMeetingDocumentAction";
import { BaseForm } from "@/shared";
import { DissertationMeetingDocument } from "@/entities";

interface UpdateDissertationMeetingDocumentFormProps {
  dissertationMeetingDocument: DissertationMeetingDocument;
}

export const UpdateDissertationMeetingDocumentForm = ({
  dissertationMeetingDocument,
}: UpdateDissertationMeetingDocumentFormProps) => {
  return (
    <BaseForm
      title="Изменить документ заседания"
      submitText="Изменить"
      action={updateDissertationMeetingDocumentAction}
    >
      <Input
        id="id"
        name="id"
        defaultValue={dissertationMeetingDocument.id}
        hidden
      />
      <TextField
        margin="normal"
        required
        slotProps={{ htmlInput: { maxLength: 255 } }}
        fullWidth
        id="document-name"
        label="Название документа"
        name="document-name"
        autoComplete="document-name"
        defaultValue={dissertationMeetingDocument.documentName}
      />
    </BaseForm>
  );
};
