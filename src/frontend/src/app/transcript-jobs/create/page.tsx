import { DissertationMeeting, getDissertationMeetingById } from "@/entities";
import { CreateTranscriptJobForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function CreateTranscriptJobCreate({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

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

  return <CreateTranscriptJobForm dissertationMeeting={dissertationMeeting} />;
}
