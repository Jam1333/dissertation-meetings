import {
  MeetingMemberRole,
  MeetingMemberRoleCard,
  MeetingMemberRolesTableLink,
} from "@/entities";
import {
  DeleteMeetingMemberRoleButton,
  ToggleMeetingMemberRoleIrrelevantButton,
  UpdateMeetingMemberRoleLink,
} from "@/features";

interface MeetingMemberRoleProfileProps {
  meetingMemberRole: MeetingMemberRole;
}

export const MeetingMemberRoleProfile = ({
  meetingMemberRole,
}: MeetingMemberRoleProfileProps) => {
  return (
    <MeetingMemberRoleCard meetingMemberRole={meetingMemberRole}>
      <UpdateMeetingMemberRoleLink id={meetingMemberRole.id} />
      <ToggleMeetingMemberRoleIrrelevantButton id={meetingMemberRole.id} />
      <DeleteMeetingMemberRoleButton id={meetingMemberRole.id} />
      <MeetingMemberRolesTableLink />
    </MeetingMemberRoleCard>
  );
};
