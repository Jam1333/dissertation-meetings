import {
  Applicant,
  Researcher,
  getAllApplicants,
  getResearcherById,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { ApplicantsList, ResearcherProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ResearcherPage({
  params,
  searchParams,
}: {
  params: Promise<{ id: string }>;
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const { id } = await params;

  let researcher: Researcher;

  try {
    researcher = await getResearcherById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let applicants: PagedList<Applicant>;

  try {
    applicants = await getAllApplicants({
      ...defaultSearchParams,
      researcherId: id,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={700}
      minWidth={325}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <ResearcherProfile researcher={researcher} />
      <ApplicantsList
        applicants={applicants}
        researcherId={id}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
