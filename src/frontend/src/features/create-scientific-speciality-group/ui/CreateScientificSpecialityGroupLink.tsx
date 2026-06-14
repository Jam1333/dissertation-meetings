import { Button } from "@mui/material";

interface CreateScientificSpecialityGroupLinkProps {
  scienceFieldId: string;
}

export const CreateScientificSpecialityGroupLink = ({
  scienceFieldId,
}: CreateScientificSpecialityGroupLinkProps) => {
  return (
    <Button
      href={`/scientific-speciality-groups/create?scienceFieldId=${scienceFieldId}`}
      variant="contained"
      color="info"
    >
      Создать
    </Button>
  );
};
