import {
  SpecialityScienceBranch,
  SpecialityScienceBranchesTable,
} from "@/entities";
import { CreateSpecialityScienceBranchLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";
import { Stack } from "@mui/material";

interface SpecialityScienceBranchesListProps {
  specialityScienceBranches: PagedList<SpecialityScienceBranch>;
  scientificSpecialityId: string;
}

export const SpecialityScienceBranchesList = ({
  specialityScienceBranches,
  scientificSpecialityId,
}: SpecialityScienceBranchesListProps) => {
  return (
    <Stack direction={"column"} gap={2}>
      <SearchBar title={"Отрасли науки специальности"} excludeSearchBar>
        <CreateSpecialityScienceBranchLink
          scientificSpecialityId={scientificSpecialityId}
        />
      </SearchBar>
      <SpecialityScienceBranchesTable
        specialityScienceBranches={specialityScienceBranches}
      />
    </Stack>
  );
};
