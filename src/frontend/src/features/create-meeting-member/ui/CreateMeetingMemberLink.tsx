import { LinkButton } from "@/shared";

interface CreateMeetingMemberLinkProps {
  dissertationMeetingId: string;
}

export const CreateMeetingMemberLink = ({
  dissertationMeetingId,
}: CreateMeetingMemberLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/meeting-members/create?dissertationMeetingId=${dissertationMeetingId}`}
      color="info"
    />
  );
};
