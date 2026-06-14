import { LinkButton } from "@/shared";

interface UpdateMeetingMemberRoleLinkProps {
  id: string;
}

export const UpdateMeetingMemberRoleLink = ({
  id,
}: UpdateMeetingMemberRoleLinkProps) => {
  return (
    <LinkButton
      title="Изменить"
      href={`/meeting-member-roles/${id}/update`}
      color="info"
    />
  );
};
