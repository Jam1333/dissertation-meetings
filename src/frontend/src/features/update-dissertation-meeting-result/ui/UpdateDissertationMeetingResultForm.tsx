import { DissertationMeetingResult } from "@/entities";
import { BaseForm } from "@/shared";
import { updateDissertationMeetingResultAction } from "../api/updateDissertationMeetingResultAction";
import { Input, TextField } from "@mui/material";

interface UpdateDissertationMeetingResultFormProps {
  dissertationMeetingResult: DissertationMeetingResult;
}

export const UpdateDissertationMeetingResultForm = ({
  dissertationMeetingResult,
}: UpdateDissertationMeetingResultFormProps) => {
  return (
    <BaseForm
      title="Изменить результат заседания"
      submitText="Изменить"
      action={updateDissertationMeetingResultAction}
    >
      <Input
        id="id"
        name="id"
        defaultValue={dissertationMeetingResult.id}
        hidden
      />
      <Input
        id="dissertation-meeting-id"
        name="dissertation-meeting-id"
        defaultValue={dissertationMeetingResult.dissertationMeetingId}
        hidden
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
        defaultValue={dissertationMeetingResult.positiveVotes}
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
        defaultValue={dissertationMeetingResult.negativeVotes}
      />
    </BaseForm>
  );
};
