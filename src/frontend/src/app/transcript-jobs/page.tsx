import {
  DissertationMeeting,
  getAllTranscriptJobs,
  getDissertationMeetingById,
  TranscriptJob,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { TranscriptJobsList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function TranscriptJobsPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);
  const dissertationMeetingId = currentSearchParams[
    "dissertationMeetingId"
  ] as string;

  let dissertationMeeting: DissertationMeeting;

  try {
    dissertationMeeting = await getDissertationMeetingById(
      dissertationMeetingId,
    );
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let transcriptJobs: PagedList<TranscriptJob>;

  try {
    transcriptJobs = await getAllTranscriptJobs({
      ...defaultSearchParams,
      dissertationMeetingId,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={600}
      minWidth={340}
      width={"65vw"}
      direction={"column"}
      spacing={2}
    >
      <TranscriptJobsList
        dissertationMeeting={dissertationMeeting}
        transcriptJobs={transcriptJobs}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
