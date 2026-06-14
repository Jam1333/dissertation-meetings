import {
  DissertationMeeting,
  DissertationMeetingDocument,
  getAllDissertationMeetingDocuments,
  getDissertationMeetingById,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { DissertationMeetingDocumentsList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function DissertationMeetingDocumentsPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);
  const dissertationMeetingId = currentSearchParams[
    "dissertationMeetingId"
  ] as string;

  let dissertationMeetingDocuments: PagedList<DissertationMeetingDocument>;

  try {
    dissertationMeetingDocuments = await getAllDissertationMeetingDocuments({
      ...defaultSearchParams,
      dissertationMeetingId,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let dissertationMeeting: DissertationMeeting;

  try {
    dissertationMeeting = await getDissertationMeetingById(
      dissertationMeetingId,
    );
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
      <DissertationMeetingDocumentsList
        dissertationMeetingDocuments={dissertationMeetingDocuments}
        searchTerm={defaultSearchParams.searchTerm}
        dissertationMeeting={dissertationMeeting}
      />
    </Stack>
  );
}
