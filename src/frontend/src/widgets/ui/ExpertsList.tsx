import { Expert, ExpertsTable } from "@/entities";
import { CreateExpertLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface ExpertsListProps {
  experts: PagedList<Expert>;
  searchTerm?: string;
}

export const ExpertsList = ({ experts, searchTerm }: ExpertsListProps) => {
  return (
    <>
      <SearchBar title="Эксперты">
        <CreateExpertLink />
      </SearchBar>
      <ExpertsTable experts={experts} searchTerm={searchTerm} />
    </>
  );
};
