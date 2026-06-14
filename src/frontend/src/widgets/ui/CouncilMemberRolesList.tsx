import { CouncilMemberRole, CouncilMemberRolesTable } from "@/entities";
import { CreateCouncilMemberRoleLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface CouncilMemberRolesListProps {
  councilMemberRoles: PagedList<CouncilMemberRole>;
  searchTerm?: string;
}

export const CouncilMemberRolesList = ({
  councilMemberRoles,
  searchTerm,
}: CouncilMemberRolesListProps) => {
  return (
    <>
      <SearchBar title="Роли членов совета">
        <CreateCouncilMemberRoleLink />
      </SearchBar>
      <CouncilMemberRolesTable
        councilMemberRoles={councilMemberRoles}
        searchTerm={searchTerm}
      />
    </>
  );
};
