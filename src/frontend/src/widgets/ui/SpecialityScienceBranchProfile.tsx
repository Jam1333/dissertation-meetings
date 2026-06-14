import {
  ScienceBranchLink,
  ScientificSpecialityLink,
  SpecialityScienceBranch,
  SpecialityScienceBranchCard,
} from "@/entities";
import {
  DeleteSpecialityScienceBranchButton,
  ToggleSpecialityScienceBranchIrrelevantButton,
} from "@/features";

interface SpecialityScienceBranchProfileProps {
  specialityScienceBranch: SpecialityScienceBranch;
}

export const SpecialityScienceBranchProfile = ({
  specialityScienceBranch,
}: SpecialityScienceBranchProfileProps) => {
  return (
    <>
      <SpecialityScienceBranchCard
        specialityScienceBranch={specialityScienceBranch}
      >
        <DeleteSpecialityScienceBranchButton
          specialityScienceBranch={specialityScienceBranch}
        />
        <ToggleSpecialityScienceBranchIrrelevantButton
          id={specialityScienceBranch.id}
        />
        <ScientificSpecialityLink
          id={specialityScienceBranch.scientificSpecialityId}
        />
        <ScienceBranchLink id={specialityScienceBranch.scienceBranchId} />
      </SpecialityScienceBranchCard>
    </>
  );
};
