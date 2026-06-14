import { Council, getAllCouncils } from "@/entities";
import {
  ErrorAlert,
  errorToProblemDetails,
  getDefaultSearchParams,
  PagedList,
} from "@/shared";
import { CouncilsList } from "@/widgets/ui/CouncilsList";
import { Stack } from "@mui/material";

export default async function CouncilsPage({
  searchParams,
}: {
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>;
}) {
  const currentSearchParams = await searchParams;

  const defaultSearchParams = getDefaultSearchParams(currentSearchParams);

  let councils: PagedList<Council>;

  try {
    councils = await getAllCouncils(defaultSearchParams);
  } catch (error) {
    return <ErrorAlert problemDetails={errorToProblemDetails(error)} />;
  }

  return (
    <Stack
      maxWidth={700}
      minWidth={350}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <CouncilsList
        councils={councils}
        searchTerm={defaultSearchParams.searchTerm}
      />
    </Stack>
  );
}
