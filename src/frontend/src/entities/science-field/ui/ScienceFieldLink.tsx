import { Button } from "@mui/material";

interface ScienceFieldLinkProps {
  id: string;
}

export const ScienceFieldLink = ({ id }: ScienceFieldLinkProps) => {
  return (
    <Button
      variant="contained"
      color="primary"
      href={`/science-fields/${id}`}
    >
      Область науки
    </Button>
  );
};
