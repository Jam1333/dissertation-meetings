"use client";

import { Input, TextField } from "@mui/material";
import { createDissertationMeetingDocumentAction } from "../api/createDissertationMeetingDocumentAction";
import { BaseForm } from "@/shared";
import { DissertationMeeting } from "@/entities";

interface CreateDissertationMeetingDocumentFormProps {
  dissertationMeeting: DissertationMeeting;
}

export const CreateDissertationMeetingDocumentForm = ({
  dissertationMeeting,
}: CreateDissertationMeetingDocumentFormProps) => {
  return (
    <BaseForm
      title="Создать документ заседания"
      submitText="Создать"
      action={createDissertationMeetingDocumentAction}
    >
      <Input
        id="dissertation-meeting-id"
        name="dissertation-meeting-id"
        defaultValue={dissertationMeeting.id}
        hidden
      />
      <TextField
        margin="normal"
        required
        slotProps={{ htmlInput: { maxLength: 100 } }}
        fullWidth
        id="dissertation-meeting"
        label="Заседание"
        name="dissertation-meeting"
        autoComplete="dissertation-meeting"
        defaultValue={dissertationMeeting.topic}
        disabled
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
