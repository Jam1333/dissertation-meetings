import { CouncilMemberRole, getCouncilMemberRoleById } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { CouncilMemberRoleProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function CouncilMemberRolePage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let councilMemberRole: CouncilMemberRole;

  try {
    councilMemberRole = await getCouncilMemberRoleById(id);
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
      <CouncilMemberRoleProfile councilMemberRole={councilMemberRole} />
    </Stack>
  );
}
