import { Researcher, getResearcherById } from "@/entities";
import {
  UpdateResearcherInformationForm,
} from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateResearcherInformationPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let researcher: Researcher;

  try {
    researcher = await getResearcherById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <UpdateResearcherInformationForm researcher={researcher} />
    </>
  );
}
