import {
  getAllScientificSpecialities,
  getScientificSpecialityGroupById,
  ScientificSpeciality,
  ScientificSpecialityGroup,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import {
  ScientificSpecialitiesList,
  ScientificSpecialityGroupProfile,
} from "@/widgets";
import { Stack } from "@mui/material";

export default async function ScientificSpecialityGroupPage({
  params,
  searchParams,
}: {
  params: Promise<{ id: string }>;
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const { id } = await params;

  let scientificSpecialityGroup: ScientificSpecialityGroup;

  try {
    scientificSpecialityGroup = await getScientificSpecialityGroupById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let scientificSpecialities: PagedList<ScientificSpeciality>;

  try {
    scientificSpecialities = await getAllScientificSpecialities({
      ...defaultSearchParams,
      scientificSpecialitiesGroupId: id,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      direction={"column"}
      spacing={2}
      width={"75vw"}
      maxWidth={"700px"}
      minWidth={"340px"}
    >
      <ScientificSpecialityGroupProfile
        scientificSpecialityGroup={scientificSpecialityGroup}
      />
      <ScientificSpecialitiesList
        scientificSpecialties={scientificSpecialities}
        searchTerm={defaultSearchParams.searchTerm}
        scientificSpecialityGroupId={id}
      />
    </Stack>
  );
}
