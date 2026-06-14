import { LinkButton } from "@/shared";

interface UpdateMeetingMemberLinkProps {
  id: string;
}

export const UpdateMeetingMemberLink = ({
  id,
}: UpdateMeetingMemberLinkProps) => {
  return (
    <LinkButton
      title="Изменить"
      href={`/meeting-members/${id}/update`}
      color="info"
    />
  );
};
