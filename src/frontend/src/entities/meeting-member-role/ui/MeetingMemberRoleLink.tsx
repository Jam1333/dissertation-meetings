import { LinkButton } from "@/shared";

interface MeetingMemberRoleLinkProps {
  id: string;
}

export const MeetingMemberRoleLink = ({ id }: MeetingMemberRoleLinkProps) => {
  return (
    <LinkButton
      title="Роль участника собрания"
      href={`/meeting-member-roles/${id}`}
    />
  );
};
