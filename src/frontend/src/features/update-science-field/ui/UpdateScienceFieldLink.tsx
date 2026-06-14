import { Button } from "@mui/material";

interface UpdateScienceFieldLinkProps {
  id: string;
}

export const UpdateScienceFieldLink = ({ id }: UpdateScienceFieldLinkProps) => {
  return <Button variant="contained" color="info" href={`/science-fields/${id}/update`}>Изменить</Button>;
};
