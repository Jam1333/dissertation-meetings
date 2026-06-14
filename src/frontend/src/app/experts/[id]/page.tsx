import {
  Expert,
  ExpertVoiceSample,
  getAllExpertVoiceSamples,
  getExpertById,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { ExpertProfile, ExpertVoiceSamplesList } from "@/widgets";
import { Stack } from "@mui/material";

export default async function ExpertPage({
  params,
  searchParams,
}: {
  params: Promise<{ id: string }>;
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const { id } = await params;

  let expert: Expert;

  try {
    expert = await getExpertById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let expertVoiceSamples: PagedList<ExpertVoiceSample>;

  try {
    expertVoiceSamples = await getAllExpertVoiceSamples({
      ...defaultSearchParams,
      expertId: id,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={700}
      minWidth={325}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <ExpertProfile expert={expert} />
      <ExpertVoiceSamplesList
        expertId={id}
        expertVoiceSamples={expertVoiceSamples}
      />
    </Stack>
  );
}
