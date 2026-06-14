import { Council, CouncilsTable } from "@/entities";
import { CreateCouncilLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface CouncilsListProps {
  councils: PagedList<Council>;
  searchTerm?: string;
}

export const CouncilsList = ({ councils, searchTerm }: CouncilsListProps) => {
  return (
    <>
      <SearchBar title="Диссертационные советы">
        <CreateCouncilLink />
      </SearchBar>
      <CouncilsTable councils={councils} searchTerm={searchTerm} />
    </>
  );
};
