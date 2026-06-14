import {
  Council,
  CouncilSpeciality,
  getAllCouncilSpecialities,
  getCouncilById,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { CouncilSpecialitiesList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function CouncilSpecialitiesPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = await getDefaultSearchParams(currentSearchParams);
  const councilId = currentSearchParams["councilId"] as string;

  let council: Council;

  try {
    council = await getCouncilById(councilId);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let councilSpecialities: PagedList<CouncilSpeciality>;

  try {
    councilSpecialities = await getAllCouncilSpecialities({
      ...defaultSearchParams,
      councilId: councilId,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={700}
      minWidth={350}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <CouncilSpecialitiesList council={council} councilSpecialities={councilSpecialities} />
    </Stack>
  );
}
