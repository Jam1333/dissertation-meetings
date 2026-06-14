import { getScienceBranchById, ScienceBranch } from "@/entities";
import { UpdateScienceBranchForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateScienceBranchPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let scienceBranch: ScienceBranch;

  try {
    scienceBranch = await getScienceBranchById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <UpdateScienceBranchForm scienceBranch={scienceBranch} />
    </>
  );
}
