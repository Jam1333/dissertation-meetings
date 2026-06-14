import { getAllResearchers, Researcher } from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { ResearchersList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ResearchersPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let researchers: PagedList<Researcher>;

  try {
    researchers = await getAllResearchers(defaultSearchParams);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={700}
      minWidth={355}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <ResearchersList
        researchers={researchers}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
