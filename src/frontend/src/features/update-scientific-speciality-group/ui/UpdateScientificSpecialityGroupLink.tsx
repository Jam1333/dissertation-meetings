import { Button } from "@mui/material";

interface UpdateScientificSpecialityGroupLinkProps {
  id: string;
}

export const UpdateScientificSpecialityGroupLink = ({
  id,
}: UpdateScientificSpecialityGroupLinkProps) => {
  return (
    <Button
      variant="contained"
      color="info"
      href={`/scientific-speciality-groups/${id}/update`}
    >
      Изменить
    </Button>
  );
};
