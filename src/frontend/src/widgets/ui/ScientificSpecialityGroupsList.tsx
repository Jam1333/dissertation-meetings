import {
  ScientificSpecialityGroup,
  ScientificSpecialityGroupsTable,
} from "@/entities";
import { CreateScientificSpecialityGroupLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";
import { Stack, Typography } from "@mui/material";

interface ScientificSpecialityGroupsListProps {
  scientificSpecialityGroups: PagedList<ScientificSpecialityGroup>;
  searchTerm?: string;
  scienceFieldId?: string;
}

export const ScientificSpecialityGroupsList = ({
  scientificSpecialityGroups,
  searchTerm,
  scienceFieldId,
}: ScientificSpecialityGroupsListProps) => {
  return (
    <Stack direction={"column"} gap={2} width={"100%"}>
      <SearchBar title="Группы специальностей">
        {scienceFieldId && (
          <CreateScientificSpecialityGroupLink
            scienceFieldId={scienceFieldId}
          />
        )}
      </SearchBar>
      <ScientificSpecialityGroupsTable
        scientificSpecialityGroups={scientificSpecialityGroups}
        searchTerm={searchTerm}
      />
    </Stack>
  );
};
