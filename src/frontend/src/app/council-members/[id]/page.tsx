import { CouncilMember, getCouncilMemberById } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { CouncilMemberProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function CouncilMemberPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let councilMember: CouncilMember;

  try {
    councilMember = await getCouncilMemberById(id);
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
      <CouncilMemberProfile councilMember={councilMember} />
    </Stack>
  );
}
