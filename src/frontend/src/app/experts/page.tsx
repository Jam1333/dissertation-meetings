import { Expert, getAllExperts } from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { ExpertsList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ExpertsPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let experts: PagedList<Expert>;

  try {
    experts = await getAllExperts(defaultSearchParams);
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
      <ExpertsList
        experts={experts}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
