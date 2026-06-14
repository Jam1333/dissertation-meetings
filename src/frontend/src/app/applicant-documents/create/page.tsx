import { Applicant, getApplicantById } from "@/entities";
import { CreateApplicantDocumentForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function CreateApplicantDocumentPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const applicantId = currentSearchParams["applicantId"] as string;

  let applicant: Applicant;

  try {
    applicant = await getApplicantById(applicantId);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return <CreateApplicantDocumentForm applicant={applicant} />;
}
