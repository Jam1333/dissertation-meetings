import { Button } from "@mui/material";
import Link from "next/link";

export const CreateScienceFieldLink = () => {
  return (
    <Link href={"/science-fields/create"}>
      <Button variant="contained" color="info">Создать</Button>
    </Link>
  );
};
