import { CouncilMemberRole, getAllCouncilMemberRoles } from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { CouncilMemberRolesList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function CouncilMemberRolesPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let councilMemberRoles: PagedList<CouncilMemberRole>;

  try {
    councilMemberRoles = await getAllCouncilMemberRoles(defaultSearchParams);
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
      <CouncilMemberRolesList
        councilMemberRoles={councilMemberRoles}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
