import {
  getScientificSpecialityGroupById,
  ScientificSpecialityGroup,
} from "@/entities";
import { UpdateScientificSpecialityGroupForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function UpdateScientificSpecialityGroupPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let scientificSpecialityGroup: ScientificSpecialityGroup;

  try {
    scientificSpecialityGroup = await getScientificSpecialityGroupById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <UpdateScientificSpecialityGroupForm
        scientificSpecialityGroup={scientificSpecialityGroup}
      />
    </>
  );
}
