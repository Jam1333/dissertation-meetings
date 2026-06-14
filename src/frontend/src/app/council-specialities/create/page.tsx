import {
  Council,
  getAllSpecialityScienceBranches,
  getCouncilById,
  SpecialityScienceBranch,
} from "@/entities";
import { CreateCouncilSpecialityForm } from "@/features";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";

export default async function CreateCouncilSpecialityPage({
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

  let specialityScienceBranches: PagedList<SpecialityScienceBranch>;

  try {
    specialityScienceBranches = await getAllSpecialityScienceBranches({
      ...defaultSearchParams,
      includeEntities: true,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <CreateCouncilSpecialityForm
      council={council}
      specialityScienceBranches={specialityScienceBranches}
    />
  );
}
