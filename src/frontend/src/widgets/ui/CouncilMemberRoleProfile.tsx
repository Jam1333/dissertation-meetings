import {
  CouncilMemberRole,
  CouncilMemberRoleCard,
  CouncilMemberRolesTableLink,
} from "@/entities";
import {
  DeleteCouncilMemberRoleButton,
  ToggleCouncilMemberRoleIrrelevantButton,
  UpdateCouncilMemberRoleLink,
} from "@/features";

interface CouncilMemberRoleProfileProps {
  councilMemberRole: CouncilMemberRole;
}

export const CouncilMemberRoleProfile = ({
  councilMemberRole,
}: CouncilMemberRoleProfileProps) => {
  return (
    <>
      <CouncilMemberRoleCard councilMemberRole={councilMemberRole}>
        <UpdateCouncilMemberRoleLink id={councilMemberRole.id} />
        <DeleteCouncilMemberRoleButton id={councilMemberRole.id} />
        <ToggleCouncilMemberRoleIrrelevantButton id={councilMemberRole.id} />
        <CouncilMemberRolesTableLink />
      </CouncilMemberRoleCard>
    </>
  );
};
