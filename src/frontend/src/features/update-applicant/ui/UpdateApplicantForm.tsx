import { Applicant } from "@/entities";
import { BaseForm } from "@/shared";
import { updateApplicantAction } from "../api/updateApplicantAction";
import { Input, TextField } from "@mui/material";

interface UpdateApplicantFormProps {
  applicant: Applicant;
}

export const UpdateApplicantForm = ({
  applicant,
}: UpdateApplicantFormProps) => {
  return (
    <BaseForm
      title="Изменить соискателя"
      submitText="Изменить"
      action={updateApplicantAction}
    >
      <Input id="id" name="id" defaultValue={applicant.id} hidden />
      <TextField
        margin="normal"
        required
        slotProps={{ htmlInput: { maxLength: 100 } }}
        fullWidth
        id="researcher"
        label="Исследователь"
        name="researcher"
        autoComplete="researcher"
        defaultValue={applicant.researcher.fullName}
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
        defaultValue={applicant.degree}
      />
    </BaseForm>
  );
};
