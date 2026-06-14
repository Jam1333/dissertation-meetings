import {
  DissertationMeetingResult,
  getDissertationMeetingResultById,
} from "@/entities";
import { UpdateDissertationMeetingResultForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateDissertationMeetingResult({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let dissertationMeetingResult: DissertationMeetingResult;

  try {
    dissertationMeetingResult = await getDissertationMeetingResultById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <UpdateDissertationMeetingResultForm
      dissertationMeetingResult={dissertationMeetingResult}
    />
  );
}
