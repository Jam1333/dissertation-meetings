import { DissertationMeeting } from "@/entities";
import { BaseForm } from "@/shared";
import { createDissertationMeetingResultAction } from "../api/createDissertationMeetingResultAction";
import { Input, TextField } from "@mui/material";

interface CreateDissertationMeetingResultFormProps {
  dissertationMeeting: DissertationMeeting;
}

export const CreateDissertationMeetingResultForm = ({
  dissertationMeeting,
}: CreateDissertationMeetingResultFormProps) => {
  return (
    <BaseForm
      title="Создать результат заседания"
      submitText="Создать"
      action={createDissertationMeetingResultAction}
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
        fullWidth
        id="dissertation-meeting"
        label="Заседание"
        name="dissertation-meeting"
        autoComplete="dissertation-meeting"
        defaultValue={dissertationMeeting.topic}
        disabled
      />
      <TextField
        type="number"
        margin="normal"
        required
        slotProps={{ htmlInput: { maxLength: 5, max: 999 } }}
        fullWidth
        id="positive-votes"
        label="Позитивные голоса"
        name="positive-votes"
        autoComplete="positive-votes"
      />
      <TextField
        type="number"
        margin="normal"
        required
        slotProps={{ htmlInput: { maxLength: 5, max: 999 } }}
        fullWidth
        id="negative-votes"
        label="Негативные голоса"
        name="negative-votes"
        autoComplete="negative-votes"
      />
    </BaseForm>
  );
};
