import {
  CouncilLink,
  CouncilMember,
  CouncilMemberCard,
  CouncilMemberRoleLink,
  CouncilMembersTableLink,
} from "@/entities";
import {
  DeleteCouncilMemberButton,
  ToggleCouncilMemberRoleIrrelevantButton,
} from "@/features";

interface CouncilMemberProfileProps {
  councilMember: CouncilMember;
}

export const CouncilMemberProfile = ({
  councilMember,
}: CouncilMemberProfileProps) => {
  return (
    <>
      <CouncilMemberCard councilMember={councilMember}>
        <ToggleCouncilMemberRoleIrrelevantButton id={councilMember.id} />
        <DeleteCouncilMemberButton councilMember={councilMember} />
        <CouncilLink id={councilMember.councilId} />
        <CouncilMemberRoleLink id={councilMember.councilMemberRoleId} />
        <CouncilMembersTableLink councilId={councilMember.councilId} />
      </CouncilMemberCard>
    </>
  );
};
