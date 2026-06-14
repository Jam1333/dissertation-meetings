import { Researcher, ResearchersTable } from "@/entities";
import { CreateResearcherLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface ResearchersListProps {
  researchers: PagedList<Researcher>;
  searchTerm?: string;
}

export const ResearchersList = ({
  researchers,
  searchTerm,
}: ResearchersListProps) => {
  return (
    <>
      <SearchBar title="Исследователи">
        <CreateResearcherLink />
      </SearchBar>
      <ResearchersTable researchers={researchers} searchTerm={searchTerm} />
    </>
  );
};
