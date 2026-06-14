import { LinkButton } from "@/shared";

interface MeetingMembersLinkProps {
  dissertationMeetingId: string;
}

export const MeetingMembersLink = ({
  dissertationMeetingId,
}: MeetingMembersLinkProps) => {
  return (
    <LinkButton
      title="Участники заседания"
      href={`/meeting-members?dissertationMeetingId=${dissertationMeetingId}`}
    />
  );
};
