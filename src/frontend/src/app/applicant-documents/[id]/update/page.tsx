import { ApplicantDocument, getApplicantDocumentById } from "@/entities";
import { UpdateApplicantDocumentForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateApplicantDocumentPage({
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

  return <UpdateApplicantDocumentForm applicantDocument={applicantDocument} />;
}
