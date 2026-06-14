import { Button } from "@mui/material";

interface UpdateScienceBranchLinkProps {
  id: string;
}

export const UpdateScienceBranchLink = ({
  id,
}: UpdateScienceBranchLinkProps) => {
  return (
    <Button
      variant="contained"
      color="info"
      href={`/science-branches/${id}/update`}
    >
      Изменить
    </Button>
  );
};
