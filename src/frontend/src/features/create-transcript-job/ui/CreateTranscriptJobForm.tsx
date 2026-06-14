"use client";

import { Checkbox, Input, InputLabel, TextField } from "@mui/material";
import { createTranscriptJobAction } from "../api/createTranscriptJobAction";
import { BaseForm } from "@/shared";
import { DissertationMeeting } from "@/entities";

interface CreateTranscriptJobFormProps {
  dissertationMeeting: DissertationMeeting;
}

export const CreateTranscriptJobForm = ({
  dissertationMeeting,
}: CreateTranscriptJobFormProps) => {
  return (
    <BaseForm
      title="Создать стенограмму"
      submitText="Создать"
      action={createTranscriptJobAction}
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
      <InputLabel>Аудио</InputLabel>
      <TextField
        type="file"
        slotProps={{ htmlInput: { accept: "audio/*" } }}
        margin="normal"
        required
        fullWidth
        id="audio"
        name="audio"
        autoComplete="audio"
      />
      <InputLabel>Улучшение текста</InputLabel>
      <Checkbox id="with-text-upgrade" name="with-text-upgrade" />
      <InputLabel>Анализ спикеров</InputLabel>
      <Checkbox id="with-speaker-assignation" name="with-speaker-assignation" />
    </BaseForm>
  );
};
