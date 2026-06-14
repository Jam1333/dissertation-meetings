import { getScienceBranchById, ScienceBranch } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { ScienceBranchProfile } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ScienceBranchPage({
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
    <Stack
      maxWidth={600}
      minWidth={340}
      width={"65vw"}
      direction={"column"}
      spacing={2}
    >
      <ScienceBranchProfile scienceBranch={scienceBranch} />
    </Stack>
  );
}
