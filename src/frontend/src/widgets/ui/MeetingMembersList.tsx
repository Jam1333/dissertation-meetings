import { DissertationMeeting, DissertationMeetingLink } from "@/entities";
import { MeetingMember, MeetingMembersTable } from "@/entities/meeting-member";
import { CreateMeetingMemberLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface MeetingMembersListProps {
  meetingMembers: PagedList<MeetingMember>;
  dissertationMeeting: DissertationMeeting;
}

export const MeetingMembersList = ({
  meetingMembers,
  dissertationMeeting,
}: MeetingMembersListProps) => {
  return (
    <>
      <SearchBar
        title={`Участники заседания (${dissertationMeeting.topic})`}
        excludeSearchBar
      >
        <CreateMeetingMemberLink
          dissertationMeetingId={dissertationMeeting.id}
        />
        <DissertationMeetingLink id={dissertationMeeting.id} />
      </SearchBar>
      <MeetingMembersTable meetingMembers={meetingMembers} />
    </>
  );
};
