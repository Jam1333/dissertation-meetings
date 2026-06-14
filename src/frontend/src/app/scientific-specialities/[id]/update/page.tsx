import { getScientificSpecialityById, ScientificSpeciality } from "@/entities";
import { UpdateScientificSpecialityForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateScientificSpecialityPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let scientificSpeciality: ScientificSpeciality;

  try {
    scientificSpeciality = await getScientificSpecialityById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <UpdateScientificSpecialityForm
        scientificSpeciality={scientificSpeciality}
      />
    </>
  );
}
