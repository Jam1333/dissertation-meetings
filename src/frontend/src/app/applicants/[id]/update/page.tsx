import { Applicant, getApplicantById } from "@/entities";
import { UpdateApplicantForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateApplicantPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let applicant: Applicant;

  try {
    applicant = await getApplicantById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return <UpdateApplicantForm applicant={applicant} />;
}
