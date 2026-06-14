import { Button } from "@mui/material";

interface CreateScientificSpecialityLinkProps {
  scientificSpecialityGroupId: string;
}

export const CreateScientificSpecialityLink = ({
  scientificSpecialityGroupId,
}: CreateScientificSpecialityLinkProps) => {
  return (
    <Button
      variant="contained"
      color="info"
      href={`/scientific-specialities/create?scientificSpecialityGroupId=${scientificSpecialityGroupId}`}
    >
      Создать
    </Button>
  );
};
