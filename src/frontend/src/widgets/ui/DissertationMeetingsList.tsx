import {
  DissertationMeeting,
  DissertationMeetingsTable,
} from "@/entities/dissertation-meeting";
import { CreateDissertationMeetingLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface DissertationMeetingsListProps {
  councilSpecialityId: string;
  dissertationMeetings: PagedList<DissertationMeeting>;
  searchTerm?: string;
}

export const DissertationMeetingsList = ({
  councilSpecialityId,
  dissertationMeetings,
  searchTerm,
}: DissertationMeetingsListProps) => {
  return (
    <>
      <SearchBar title="Заседания">
        <CreateDissertationMeetingLink councilSpecialityId={councilSpecialityId} />
      </SearchBar>
      <DissertationMeetingsTable
        dissertationMeetings={dissertationMeetings}
        searchTerm={searchTerm}
      />
    </>
  );
};
