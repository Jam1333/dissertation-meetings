import {
  Council,
  CouncilMemberRole,
  Expert,
  getAllCouncilMemberRoles,
  getAllExperts,
  getCouncilById,
  getCouncilMemberRoleById,
  getExpertById,
} from "@/entities";
import { CreateCouncilMemberForm } from "@/features";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";

export default async function CreateCouncilMember({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  const councilId = currentSearchParams["councilId"] as string;
  const expertId = currentSearchParams["expertId"] as string | undefined;
  const councilMemberRoleId = currentSearchParams["councilMemberRoleId"] as
    | string
    | undefined;

  let council: Council;

  try {
    council = await getCouncilById(councilId);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let expert: Expert | undefined;
  let experts: PagedList<Expert> | undefined;

  try {
    if (expertId) {
      expert = await getExpertById(expertId);
    } else {
      experts = await getAllExperts(defaultSearchParams);
    }
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  let councilMemberRole: CouncilMemberRole | undefined;
  let councilMemberRoles: PagedList<CouncilMemberRole> | undefined;

  try {
    if (councilMemberRoleId) {
      councilMemberRole = await getCouncilMemberRoleById(councilMemberRoleId);
    } else if (expertId) {
      councilMemberRoles = await getAllCouncilMemberRoles(defaultSearchParams);
    }
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <CreateCouncilMemberForm
        council={council}
        expert={expert}
        councilMemberRole={councilMemberRole}
        experts={experts}
        councilMemberRoles={councilMemberRoles}
      />
    </>
  );
}
