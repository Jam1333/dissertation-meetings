import { LinkButton } from "@/shared";

interface ResearcherLinkProps {
  id: string;
}

export const ResearcherLink = ({ id }: ResearcherLinkProps) => {
  return <LinkButton title="Исследователь" href={`/researchers/${id}`} />;
};
