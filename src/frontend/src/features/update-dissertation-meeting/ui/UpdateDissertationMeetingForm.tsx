"use client";

import { DissertationMeeting } from "@/entities";
import { BaseForm } from "@/shared";
import { updateDissertationMeetingAction } from "../api/updateDissertationMeetingAction";
import { Input, TextField, Typography } from "@mui/material";

interface UpdateDissertationMeetingFormProps {
  dissertationMeeting: DissertationMeeting;
}

export const UpdateDissertationMeetingForm = ({
  dissertationMeeting,
}: UpdateDissertationMeetingFormProps) => {
  return (
    <>
      <BaseForm
        title="Изменить заседание"
        submitText="Изменить"
        action={updateDissertationMeetingAction}
      >
        <Input id="id" name="id" defaultValue={dissertationMeeting.id} hidden />
        <TextField
          margin="normal"
          required
          slotProps={{ htmlInput: { maxLength: 512 } }}
          fullWidth
          id="topic"
          label="Тема"
          name="topic"
          autoComplete="topic"
          defaultValue={dissertationMeeting.topic}
        />
        <TextField
          margin="normal"
          required
          slotProps={{ htmlInput: { maxLength: 100 } }}
          fullWidth
          id="dissertation-type"
          label="Тип диссертации"
          name="dissertation-type"
          autoComplete="dissertation-type"
          defaultValue={dissertationMeeting.dissertationType}
        />
        <TextField
          margin="normal"
          required
          slotProps={{ htmlInput: { maxLength: 512 } }}
          fullWidth
          id="defence-place"
          label="Место защиты"
          name="defence-place"
          autoComplete="defence-place"
          defaultValue={dissertationMeeting.defencePlace}
        />
        <Typography>Дата защиты</Typography>
        <TextField
          type="datetime-local"
          margin="normal"
          required
          fullWidth
          id="defence-date-time"
          // label="Дата защиты"
          name="defence-date-time"
          autoComplete="defence-date-time"
        />
      </BaseForm>
    </>
  );
};
