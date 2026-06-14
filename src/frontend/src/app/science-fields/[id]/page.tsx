import {
  getAllScientificSpecialityGroups,
  getScienceFieldById,
  ScienceField,
  ScientificSpecialityGroup,
} from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { ScienceFieldProfile, ScientificSpecialityGroupsList } from "@/widgets";
import { Stack } from "@mui/material";
import { Metadata } from "next";

export const metadata: Metadata = {
  title: "Область науки",
  description: "Dissertation meetings science field",
};

export default async function ScienceFieldPage({
  params,
  searchParams,
}: {
  params: Promise<{ id: string }>;
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const { id } = await params;

  let scienceField: ScienceField;

  try {
    scienceField = await getScienceFieldById(id);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let scientificSpecialityGroups: PagedList<ScientificSpecialityGroup>;

  try {
    scientificSpecialityGroups = await getAllScientificSpecialityGroups({
      ...defaultSearchParams,
      scienceFieldId: id,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      width={"75vw"}
      maxWidth={"700px"}
      minWidth={"340px"}
      direction={"column"}
      gap={2}
    >
      <ScienceFieldProfile scienceField={scienceField} />
      <ScientificSpecialityGroupsList
        scientificSpecialityGroups={scientificSpecialityGroups}
        searchTerm={defaultSearchParams.searchTerm}
        scienceFieldId={id}
      />
    </Stack>
  );
}
