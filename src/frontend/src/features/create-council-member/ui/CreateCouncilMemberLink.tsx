import { LinkButton } from "@/shared";

interface CreateCouncilMemberLinkProps {
  councilId: string;
}

export const CreateCouncilMemberLink = ({
  councilId,
}: CreateCouncilMemberLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/council-members/create?councilId=${councilId}`}
      color="info"
    />
  );
};
