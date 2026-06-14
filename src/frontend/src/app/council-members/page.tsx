import {
  Council,
  CouncilMember,
  getAllCouncilMembers,
  getCouncilById,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { CouncilMembersList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function CouncilMembersPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);
  const councilId = currentSearchParams["councilId"] as string;

  let council: Council;

  try {
    council = await getCouncilById(councilId);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let councilMembers: PagedList<CouncilMember>;

  try {
    councilMembers = await getAllCouncilMembers({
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
      <CouncilMembersList council={council} councilMembers={councilMembers} />
    </Stack>
  );
}
