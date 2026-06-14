import { Expert, getExpertById } from "@/entities";
import { UpdateExpertInformationForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateExpertInformationPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let expert: Expert;

  try {
    expert = await getExpertById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <UpdateExpertInformationForm expert={expert} />
    </>
  );
}
