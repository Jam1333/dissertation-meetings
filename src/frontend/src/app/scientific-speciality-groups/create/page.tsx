import { getScienceFieldById, ScienceField } from "@/entities";
import { CreateScientificSpecialityGroupForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";

export default async function CreateScientificSpecialityGroupPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const scienceFieldId = currentSearchParams["scienceFieldId"] as string;

  let scienceField: ScienceField;

  try {
    scienceField = await getScienceFieldById(scienceFieldId);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <CreateScientificSpecialityGroupForm
        scienceField={scienceField}
      ></CreateScientificSpecialityGroupForm>
    </>
  );
}
