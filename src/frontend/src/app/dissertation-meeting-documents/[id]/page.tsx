import {
  DissertationMeetingDocument,
  getDissertationMeetingDocumentById,
} from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { DissertationMeetingDocumentProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function DissertationMeetingDocumentPage({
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
    <Stack
      maxWidth={700}
      minWidth={350}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <DissertationMeetingDocumentProfile
        dissertationMeetingDocument={dissertationMeetingDocument}
      />
    </Stack>
  );
}
