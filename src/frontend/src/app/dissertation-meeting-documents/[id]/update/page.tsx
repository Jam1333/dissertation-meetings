import {
  DissertationMeetingDocument,
  getDissertationMeetingDocumentById,
} from "@/entities";
import { UpdateDissertationMeetingDocumentForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateDissertationMeetingDocument({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let dissertationMeetingDocument: DissertationMeetingDocument;

  try {
    dissertationMeetingDocument = await getDissertationMeetingDocumentById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <UpdateDissertationMeetingDocumentForm
      dissertationMeetingDocument={dissertationMeetingDocument}
    />
  );
}
