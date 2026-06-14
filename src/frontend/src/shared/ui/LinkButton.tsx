import { Button } from "@mui/material";
import Link from "next/link";

interface LinkButtonProps {
  title: string;
  href: string;
  color?:
    | "primary"
    | "inherit"
    | "secondary"
    | "success"
    | "error"
    | "info"
    | "warning";
}

export const LinkButton = ({ title, href, color }: LinkButtonProps) => {
  return (
    <Link href={href}>
      <Button variant="contained" color={color ?? "primary"}>
        {title}
      </Button>
    </Link>
  );
};
