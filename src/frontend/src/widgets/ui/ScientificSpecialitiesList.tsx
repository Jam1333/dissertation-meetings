import { ScientificSpecialitiesTable, ScientificSpeciality } from "@/entities";
import { CreateScientificSpecialityLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";
import { Stack } from "@mui/material";

interface ScientificSpecialitiesListProps {
  scientificSpecialties: PagedList<ScientificSpeciality>;
  searchTerm?: string;
  scientificSpecialityGroupId: string;
}

export const ScientificSpecialitiesList = ({
  scientificSpecialties,
  searchTerm,
  scientificSpecialityGroupId,
}: ScientificSpecialitiesListProps) => {
  return (
    <Stack direction={"column"} gap={2}>
      <SearchBar title="Научные специальности">
        <CreateScientificSpecialityLink
          scientificSpecialityGroupId={scientificSpecialityGroupId}
        />
      </SearchBar>
      <ScientificSpecialitiesTable
        scientificSpecialities={scientificSpecialties}
        searchTerm={searchTerm}
      />
    </Stack>
  );
};
