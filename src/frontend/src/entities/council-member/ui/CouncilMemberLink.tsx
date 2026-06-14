import { LinkButton } from "@/shared";

interface CouncilMemberLinkProps {
  id: string;
}

export const CouncilMemberLink = ({ id }: CouncilMemberLinkProps) => {
  return (
    <LinkButton
      title="Член диссертационного совета"
      href={`/council-members/${id}`}
    />
  );
};
