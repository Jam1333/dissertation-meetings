import {
  ScienceBranch,
  ScienceBranchCard,
  ScienceBranchesTableLink,
} from "@/entities";
import {
  DeleteScienceBranchButton,
  ToggleScienceBranchIrrelevantButton,
  UpdateScienceBranchLink,
} from "@/features";

interface ScienceBranchProfileProps {
  scienceBranch: ScienceBranch;
}

export const ScienceBranchProfile = ({
  scienceBranch,
}: ScienceBranchProfileProps) => {
  return (
    <>
      <ScienceBranchCard scienceBranch={scienceBranch}>
        <UpdateScienceBranchLink id={scienceBranch.id} />
        <DeleteScienceBranchButton id={scienceBranch.id} />
        <ToggleScienceBranchIrrelevantButton id={scienceBranch.id} />
        <ScienceBranchesTableLink />
      </ScienceBranchCard>
    </>
  );
};
