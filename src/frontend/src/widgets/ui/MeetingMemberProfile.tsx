import {
  DissertationMeetingLink,
  MeetingMember,
  MeetingMemberCard,
  MeetingMembersLink,
} from "@/entities";
import {
  DeleteMeetingMemberButton,
  ToggleMeetingMemberIrrelevantButton,
  UpdateMeetingMemberLink,
} from "@/features";

interface MeetingMemberProfileProps {
  meetingMember: MeetingMember;
}

export const MeetingMemberProfile = ({
  meetingMember,
}: MeetingMemberProfileProps) => {
  return (
    <MeetingMemberCard meetingMember={meetingMember}>
      <UpdateMeetingMemberLink id={meetingMember.id} />
      <ToggleMeetingMemberIrrelevantButton meetingMember={meetingMember} />
      <DeleteMeetingMemberButton meetingMember={meetingMember} />
      <MeetingMembersLink
        dissertationMeetingId={meetingMember.dissertationMeetingId}
      />
      <DissertationMeetingLink id={meetingMember.dissertationMeetingId} />
    </MeetingMemberCard>
  );
};
