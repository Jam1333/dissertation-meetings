import { Council, getCouncilById } from "@/entities";
import { DownloadCouncilAbsentReportForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function CouncilAbsentReportPage({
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

  return <DownloadCouncilAbsentReportForm council={council} />;
}
