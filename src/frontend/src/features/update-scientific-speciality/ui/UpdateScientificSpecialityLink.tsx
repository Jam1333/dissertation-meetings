import { Button } from "@mui/material";

interface UpdateScientificSpecialityLinkProps {
  id: string;
}

export const UpdateScientificSpecialityLink = ({
  id,
}: UpdateScientificSpecialityLinkProps) => {
  return (
    <Button
      variant="contained"
      color="info"
      href={`/scientific-specialities/${id}/update`}
    >
      Изменить
    </Button>
  );
};
