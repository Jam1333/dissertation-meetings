import {
  Council,
  CouncilLink,
  CouncilSpecialitiesTable,
  CouncilSpeciality,
} from "@/entities";
import { CreateCouncilSpecialityLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface CouncilSpecialitiesListProps {
  council: Council;
  councilSpecialities: PagedList<CouncilSpeciality>;
}

export const CouncilSpecialitiesList = ({
  council,
  councilSpecialities,
}: CouncilSpecialitiesListProps) => {
  return (
    <>
      <SearchBar
        title={`Направления диссертационного совета (${council.cipher})`}
        excludeSearchBar
      >
        <CreateCouncilSpecialityLink councilId={council.id} />
        <CouncilLink id={council.id} />
      </SearchBar>
      <CouncilSpecialitiesTable councilSpecialities={councilSpecialities} />
    </>
  );
};
