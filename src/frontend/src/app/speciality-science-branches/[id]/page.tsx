import {
  getSpecialityScienceBranchById,
  SpecialityScienceBranch,
} from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { SpecialityScienceBranchProfile } from "@/widgets";
import { Box } from "@mui/material";

export default async function SpecialityScienceBranchPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let specialityScienceBranch: SpecialityScienceBranch;

  try {
    specialityScienceBranch = await getSpecialityScienceBranchById(id, true);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Box width={"75vw"} maxWidth={"700px"} minWidth={"340px"}>
      <SpecialityScienceBranchProfile
        specialityScienceBranch={specialityScienceBranch}
      />
    </Box>
  );
}
