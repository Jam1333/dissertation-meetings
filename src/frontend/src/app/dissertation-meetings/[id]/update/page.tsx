import { DissertationMeeting, getDissertationMeetingById } from "@/entities";
import { UpdateDissertationMeetingForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function DissertationMeetingPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let dissertationMeeting: DissertationMeeting;

  try {
    dissertationMeeting = await getDissertationMeetingById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <UpdateDissertationMeetingForm dissertationMeeting={dissertationMeeting} />
  );
}
