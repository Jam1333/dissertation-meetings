"use client";

import { Input, TextField } from "@mui/material";
import { createApplicantAction } from "../api/createApplicantAction";
import { BaseForm } from "@/shared";
import { Researcher } from "@/entities";

interface CreateApplicantFormProps {
  researcher: Researcher;
}

export const CreateApplicantForm = ({
  researcher,
}: CreateApplicantFormProps) => {
  return (
    <BaseForm
      title="Создать соискателя"
      submitText="Создать"
      action={createApplicantAction}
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
        margin="normal"
        required
        slotProps={{ htmlInput: { maxLength: 100 } }}
        fullWidth
        id="degree"
        label="Научная степень"
        name="degree"
        autoComplete="degree"
      />
    </BaseForm>
  );
};
