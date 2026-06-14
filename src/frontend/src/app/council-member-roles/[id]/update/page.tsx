import { CouncilMemberRole, getCouncilMemberRoleById } from "@/entities";
import { UpdateCouncilMemberRoleForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateCouncilMemberRole({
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

  return <UpdateCouncilMemberRoleForm councilMemberRole={councilMemberRole} />;
}
