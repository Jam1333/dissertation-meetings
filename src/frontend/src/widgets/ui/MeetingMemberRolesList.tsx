import { MeetingMemberRole, MeetingMemberRolesTable } from "@/entities";
import { CreateMeetingMemberRoleLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface MeetingMemberRolesListProps {
  meetingMemberRoles: PagedList<MeetingMemberRole>;
  searchTerm?: string;
}

export const MeetingMemberRolesList = ({
  meetingMemberRoles,
  searchTerm,
}: MeetingMemberRolesListProps) => {
  return (
    <>
      <SearchBar title="Роли участника собрания">
        <CreateMeetingMemberRoleLink />
      </SearchBar>
      <MeetingMemberRolesTable
        meetingMemberRoles={meetingMemberRoles}
        searchTerm={searchTerm}
      />
    </>
  );
};
