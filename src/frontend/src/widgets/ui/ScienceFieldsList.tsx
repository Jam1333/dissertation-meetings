import { ScienceField, ScienceFieldsTable } from "@/entities";
import { CreateScienceFieldLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";
import { Stack } from "@mui/material";

interface ScienceFieldsListProps {
  scienceFields: PagedList<ScienceField>;
  searchTerm?: string;
}

export const ScienceFieldsList = ({
  scienceFields,
  searchTerm,
}: ScienceFieldsListProps) => {
  return (
    <Stack
      maxWidth={700}
      minWidth={340}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <SearchBar title="Области науки">
        <CreateScienceFieldLink />
      </SearchBar>
      <ScienceFieldsTable
        scienceFields={scienceFields}
        searchTerm={searchTerm}
      />
    </Stack>
  );
};
