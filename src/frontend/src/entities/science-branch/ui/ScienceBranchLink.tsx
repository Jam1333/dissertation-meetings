import { LinkButton } from "@/shared";
import { Button } from "@mui/material";
import Link from "next/link";

interface ScienceBranchLinkProps {
    id: string;
}

export const ScienceBranchLink = ({id}: ScienceBranchLinkProps) => {
    return <LinkButton title={"Отрасль науки"} href={`/science-branches/${id}`} />
}