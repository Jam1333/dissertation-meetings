import {
  getAllScienceBranches,
  getScientificSpecialityById,
  ScienceBranch,
  ScientificSpeciality,
} from "@/entities";
import { CreateSpecialityScienceBranchForm } from "@/features";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { Box } from "@mui/material";

export default async function CreateSpecialityScienceBranchPage({
  params,
  searchParams,
}: {
  params: Promise<{ id: string }>;
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const scientificSpecialityId = currentSearchParams[
    "scientificSpecialityId"
  ] as string;

  let scientificSpeciality: ScientificSpeciality;

  try {
    scientificSpeciality = await getScientificSpecialityById(
      scientificSpecialityId,
    );
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let scienceBranches: PagedList<ScienceBranch>;

  try {
    scienceBranches = await getAllScienceBranches(defaultSearchParams);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Box width={"70vw"} maxWidth={"650px"} minWidth={"340px"}>
      <CreateSpecialityScienceBranchForm
        scientificSpeciality={scientificSpeciality}
        scienceBranches={scienceBranches}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Box>
  );
}
