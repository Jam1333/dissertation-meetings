import {
  CouncilSpeciality,
  DissertationMeeting,
  getAllDissertationMeetings,
  getCouncilSpecialityById,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { CouncilSpecialityProfile, DissertationMeetingsList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function CouncilSpecialityPage({
  params,
  searchParams,
}: {
  params: Promise<{ id: string }>;
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const { id } = await params;

  let councilSpeciality: CouncilSpeciality;

  try {
    councilSpeciality = await getCouncilSpecialityById(id);
  } catch (error) {
    return (
      <ErrorAlert problemDetails={errorToProblemDetails(error)}></ErrorAlert>
    );
  }

  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let dissertationMeetings: PagedList<DissertationMeeting>;

  try {
    dissertationMeetings = await getAllDissertationMeetings({
      ...defaultSearchParams,
      councilSpecialityId: id,
    });
  } catch (error) {
    return (
      <ErrorAlert problemDetails={errorToProblemDetails(error)}></ErrorAlert>
    );
  }

  return (
    <Stack
      maxWidth={850}
      minWidth={350}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <CouncilSpecialityProfile councilSpeciality={councilSpeciality} />
      <DissertationMeetingsList
        councilSpecialityId={id}
        dissertationMeetings={dissertationMeetings}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
