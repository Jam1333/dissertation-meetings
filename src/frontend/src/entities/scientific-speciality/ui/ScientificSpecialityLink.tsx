import { Button } from "@mui/material";
import Link from "next/link";

interface ScientificSpecialityLinkProps {
  id: string;
}

export const ScientificSpecialityLink = ({
  id,
}: ScientificSpecialityLinkProps) => {
  return (
    <Link href={`/scientific-specialities/${id}`}>
      <Button variant="contained" color="primary">
        Научная специальность
      </Button>
    </Link>
  );
};
