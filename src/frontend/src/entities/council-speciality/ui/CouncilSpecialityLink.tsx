import { LinkButton } from "@/shared";

interface CouncilSpecialityLinkProps {
  id: string;
}

export const CouncilSpecialityLink = ({ id }: CouncilSpecialityLinkProps) => {
  return (
    <LinkButton
      title="Направление диссертационного совета"
      href={`/council-specialities/${id}`}
    />
  );
};
