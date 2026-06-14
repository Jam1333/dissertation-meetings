import {
  Applicant,
  ApplicantDocument,
  getAllApplicantDocuments,
  getApplicantById,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { ApplicantDocumentsList, ApplicantProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ApplicantPage({
  params,
  searchParams,
}: {
  params: Promise<{ id: string }>;
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const { id } = await params;

  let applicant: Applicant;

  try {
    applicant = await getApplicantById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let applicantDocuments: PagedList<ApplicantDocument>;

  try {
    applicantDocuments = await getAllApplicantDocuments({
      ...defaultSearchParams,
      applicantId: id,
    });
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
      <ApplicantProfile applicant={applicant} />
      <ApplicantDocumentsList
        applicantDocuments={applicantDocuments}
        applicantId={id}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
