import {
  getAllSpecialityScienceBranches,
  getScientificSpecialityById,
  ScientificSpeciality,
  SpecialityScienceBranch,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import {
  ScientificSpecialityProfile,
  SpecialityScienceBranchesList,
} from "@/widgets";
import { Stack } from "@mui/material";

export default async function ScientificSpecialityPage({
  params,
  searchParams,
}: {
  params: Promise<{ id: string }>;
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const { id } = await params;

  let scientificSpeciality: ScientificSpeciality;

  try {
    scientificSpeciality = await getScientificSpecialityById(id, false);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  const currentSearchParams = await searchParams;
  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let specialityScienceBranches: PagedList<SpecialityScienceBranch>;

  try {
    specialityScienceBranches = await getAllSpecialityScienceBranches({
      ...defaultSearchParams,
      scientificSpecialityId: id,
      includeEntities: true,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      width={"75vw"}
      maxWidth={"700px"}
      minWidth={"340px"}
      direction={"column"}
      gap={2}
    >
      <ScientificSpecialityProfile
        scientificSpeciality={scientificSpeciality}
      />
      <SpecialityScienceBranchesList
        specialityScienceBranches={specialityScienceBranches}
        scientificSpecialityId={id}
      />
    </Stack>
  );
}
