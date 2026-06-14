import { ScienceBranch, ScienceBranchesTable } from "@/entities";
import { CreateScienceBranchLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface ScienceBranchesListProps {
  scienceBranches: PagedList<ScienceBranch>;
  searchTerm?: string;
}

export const ScienceBranchesList = ({
  scienceBranches,
  searchTerm,
}: ScienceBranchesListProps) => {
  return (
    <>
      <SearchBar title="Отрасли науки">
        <CreateScienceBranchLink />
      </SearchBar>
      <ScienceBranchesTable
        scienceBranches={scienceBranches}
        searchTerm={searchTerm}
      />
    </>
  );
};
