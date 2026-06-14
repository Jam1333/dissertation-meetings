import {
  Council,
  CouncilLink,
  CouncilMember,
  CouncilMembersTable,
} from "@/entities";
import { CreateCouncilMemberLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface CouncilMembersListProps {
  council: Council;
  councilMembers: PagedList<CouncilMember>;
}

export const CouncilMembersList = ({
  council,
  councilMembers,
}: CouncilMembersListProps) => {
  return (
    <>
      <SearchBar
        title={`Члены диссертационного совета (${council.cipher})`}
        excludeSearchBar
      >
        <CreateCouncilMemberLink councilId={council.id} />
        <CouncilLink id={council.id} />
      </SearchBar>
      <CouncilMembersTable councilMembers={councilMembers} />
    </>
  );
};
