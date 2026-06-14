import {
  DissertationMeeting,
  DissertationMeetingLink,
  TranscriptJob,
  TranscriptJobsTable,
} from "@/entities";
import { CreateTranscriptJobLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface TranscriptJobsListProps {
  dissertationMeeting: DissertationMeeting;
  transcriptJobs: PagedList<TranscriptJob>;
  searchTerm?: string;
}

export const TranscriptJobsList = ({
  dissertationMeeting,
  transcriptJobs,
  searchTerm,
}: TranscriptJobsListProps) => {
  return (
    <>
      <SearchBar title={`Стенограммы (${dissertationMeeting.topic})`}>
        <CreateTranscriptJobLink
          dissertationMeetingId={dissertationMeeting.id}
        />
        <DissertationMeetingLink id={dissertationMeeting.id} />
      </SearchBar>
      <TranscriptJobsTable
        transcriptJobs={transcriptJobs}
        searchTerm={searchTerm}
      />
    </>
  );
};
