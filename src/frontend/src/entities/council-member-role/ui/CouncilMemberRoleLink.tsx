import { LinkButton } from "@/shared";

interface CouncilMemberRoleLinkProps {
  id: string;
}

export const CouncilMemberRoleLink = ({ id }: CouncilMemberRoleLinkProps) => {
  return (
    <LinkButton
      title="Роль участника совета"
      href={`/council-member-roles/${id}`}
    />
  );
};
