import {
  Applicant,
  CouncilSpeciality,
  getAllApplicants,
  getApplicantById,
  getCouncilSpecialityById,
} from "@/entities";
import { CreateDissertationMeetingForm } from "@/features";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";

export default async function CreateDissertationMeetingPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const councilSpecialityId = currentSearchParams[
    "councilSpecialityId"
  ] as string;
  const applicantId = currentSearchParams["applicantId"] as string | undefined;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let councilSpeciality: CouncilSpeciality;

  try {
    councilSpeciality = await getCouncilSpecialityById(councilSpecialityId);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let applicant: Applicant | undefined;

  if (applicantId) {
    try {
      applicant = await getApplicantById(applicantId);
    } catch (error) {
      return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
    }
  }

  let applicants: PagedList<Applicant> | undefined;

  if (!applicantId) {
    try {
      applicants = await getAllApplicants(defaultSearchParams);
    } catch (error) {
      return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
    }
  }

  return (
    <CreateDissertationMeetingForm
      councilSpeciality={councilSpeciality}
      applicant={applicant}
      applicants={applicants}
      searchTerm={defaultSearchParams.searchTerm}
    />
  );
}
