import { getAllScienceFields, ScienceField } from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { ScienceFieldsList } from "@/widgets";
import { Metadata } from "next/types";

export const metadata: Metadata = {
  title: "Области науки",
  description: "Dissertation meetings application's science fields",
};

export default async function ScienceFields({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const { page, pageSize, searchTerm, ignoreIrrelevant } =
    getDefaultSearchParams(currentSearchParams);

  let scienceFields: PagedList<ScienceField>;

  try {
    scienceFields = await getAllScienceFields({
      page: page,
      pageSize: pageSize,
      searchTerm: searchTerm,
      ignoreIrrelevant: ignoreIrrelevant,
    });
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <>
      <ScienceFieldsList
        scienceFields={scienceFields}
        searchTerm={searchTerm}
      />
    </>
  );
}
