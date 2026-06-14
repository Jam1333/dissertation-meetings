import { Button } from "@mui/material";

interface ScientificSpecialityGroupLinkProps {
  id: string;
}

export const ScientificSpecialityGroupLink = ({
  id,
}: ScientificSpecialityGroupLinkProps) => {
  return (
    <Button
      variant="contained"
      color="primary"
      href={`/scientific-speciality-groups/${id}`}
    >
      Группа специальностей
    </Button>
  );
};
