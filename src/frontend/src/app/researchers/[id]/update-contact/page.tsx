import { Researcher, getResearcherById } from "@/entities";
import { UpdateResearcherContactForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateResearcherContactPage({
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
      <UpdateResearcherContactForm researcher={researcher} />
    </>
  );
}
