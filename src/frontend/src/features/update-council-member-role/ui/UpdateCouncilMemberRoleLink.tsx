import { LinkButton } from "@/shared";

interface UpdateCouncilMemberRoleLink {
  id: string;
}

export const UpdateCouncilMemberRoleLink = ({
  id,
}: UpdateCouncilMemberRoleLink) => {
  return (
    <LinkButton
      title="Изменить"
      href={`/council-member-roles/${id}/update`}
      color="info"
    />
  );
};
