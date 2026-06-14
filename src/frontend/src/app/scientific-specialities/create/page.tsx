import {
  getScientificSpecialityGroupById,
  ScientificSpecialityGroup,
} from "@/entities";
import {
  CreateScientificSpecialityForm,
} from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function CreateScientificSpecialityPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const scientificSpecialityGroupId = currentSearchParams[
    "scientificSpecialityGroupId"
  ] as string;

  let scientificSpecialityGroup: ScientificSpecialityGroup;

  try {
    scientificSpecialityGroup = await getScientificSpecialityGroupById(
      scientificSpecialityGroupId,
    );
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <CreateScientificSpecialityForm
        scientificSpecialityGroup={scientificSpecialityGroup}
      />
    </>
  );
}
