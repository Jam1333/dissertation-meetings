import {
  DissertationMeeting,
  DissertationMeetingDocument,
  DissertationMeetingDocumentsTable,
  DissertationMeetingLink,
} from "@/entities";
import { CreateDissertationMeetingDocumentLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface DissertationMeetingDocumentsListProps {
  dissertationMeetingDocuments: PagedList<DissertationMeetingDocument>;
  searchTerm?: string;
  dissertationMeeting: DissertationMeeting;
}

export const DissertationMeetingDocumentsList = ({
  dissertationMeetingDocuments,
  searchTerm,
  dissertationMeeting,
}: DissertationMeetingDocumentsListProps) => {
  return (
    <>
      <SearchBar title={`Документы заседания (${dissertationMeeting.topic})`}>
        <CreateDissertationMeetingDocumentLink
          dissertationMeetingId={dissertationMeeting.id}
        />
        <DissertationMeetingLink id={dissertationMeeting.id} />
      </SearchBar>
      <DissertationMeetingDocumentsTable
        dissertationMeetingDocuments={dissertationMeetingDocuments}
        searchTerm={searchTerm}
      />
    </>
  );
};
