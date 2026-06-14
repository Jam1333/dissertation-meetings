import { ApplicantDocument, getApplicantDocumentById } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { ApplicantDocumentProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ApplicantDocumentPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let applicantDocument: ApplicantDocument;

  try {
    applicantDocument = await getApplicantDocumentById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={650}
      minWidth={350}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <ApplicantDocumentProfile applicantDocument={applicantDocument} />
    </Stack>
  );
}
