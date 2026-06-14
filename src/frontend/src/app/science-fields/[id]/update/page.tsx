import { getScienceFieldById, ScienceField } from "@/entities";
import { UpdateScienceFieldForm } from "@/features";
import { ErrorAlert, errorToProblemDetails } from "@/shared";
import { Metadata } from "next";

export const metadata: Metadata = {
  title: "Изменить область науки",
  description: "Dissertation meetings science field",
};

export default async function UpdateScienceFieldPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;

  let scienceField: ScienceField;

  try {
    scienceField = await getScienceFieldById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <UpdateScienceFieldForm scienceField={scienceField} />
    </>
  );
}
