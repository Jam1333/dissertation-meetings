import { getAllScienceBranches, ScienceBranch } from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { ScienceBranchesList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ScienceBranchesPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let scienceBranches: PagedList<ScienceBranch>;

  try {
    scienceBranches = await getAllScienceBranches(defaultSearchParams);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={600}
      minWidth={340}
      width={"65vw"}
      direction={"column"}
      spacing={2}
    >
      <ScienceBranchesList
        scienceBranches={scienceBranches}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
