import { Researcher } from "@/entities";
import { BaseForm } from "@/shared";
import { Input, TextField } from "@mui/material";
import { createResearcherVoiceSampleAction } from "../api/createResearcherVoiceSampleAction";

interface CreateResearcherVoiceSampleFormProps {
  researcher: Researcher;
}

export const CreateResearcherVoiceSampleForm = ({
  researcher,
}: CreateResearcherVoiceSampleFormProps) => {
  return (
    <BaseForm
      title="Создать пример голоса соискателя"
      submitText="Создать"
      action={createResearcherVoiceSampleAction}
    >
      <Input
        id="researcher-id"
        name="researcher-id"
        defaultValue={researcher.id}
        hidden
      />
      <TextField
        margin="normal"
        required
        slotProps={{ htmlInput: { maxLength: 100 } }}
        fullWidth
        id="researcher"
        label="Исследователь"
        name="researcher"
        autoComplete="researcher"
        defaultValue={researcher.fullName}
        disabled
      />
      <TextField
        type="file"
        margin="normal"
        required
        slotProps={{ htmlInput: { maxLength: 100, accept: ".mp3, .wav, audio/mpeg, audio/wav" } }}
        fullWidth
        id="file"
        name="file"
        autoComplete="file"
      />
    </BaseForm>
  );
};
