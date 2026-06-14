import { LinkButton } from "@/shared";

interface CouncilMembersTableLinkProps {
  councilId: string;
}

export const CouncilMembersTableLink = ({
  councilId,
}: CouncilMembersTableLinkProps) => {
  return (
    <LinkButton
      title="Члены диссертационного совета"
      href={`/council-members?councilId=${councilId}`}
    />
  );
};
