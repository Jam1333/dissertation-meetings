import { Council, getCouncilById } from "@/entities";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { CouncilProfile } from "@/widgets/ui/CouncilProfile";
import { Stack } from "@mui/material";

export default async function CouncilPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let council: Council;

  try {
    council = await getCouncilById(id);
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
      <CouncilProfile council={council} />
    </Stack>
  );
}
