import {
  CouncilLink,
  CouncilSpecialitiesTableLink,
  CouncilSpeciality,
  CouncilSpecialityCard,
  ScienceBranchLink,
  ScientificSpecialityLink,
} from "@/entities";
import {
  DeleteCouncilSpecialityButton,
  ToggleCouncilSpecialityIrrelevantButton,
} from "@/features";

interface CouncilSpecialityProfileProps {
  councilSpeciality: CouncilSpeciality;
}

export const CouncilSpecialityProfile = ({
  councilSpeciality,
}: CouncilSpecialityProfileProps) => {
  return (
    <CouncilSpecialityCard councilSpeciality={councilSpeciality}>
      <ToggleCouncilSpecialityIrrelevantButton
        councilSpeciality={councilSpeciality}
      />
      <DeleteCouncilSpecialityButton councilSpeciality={councilSpeciality} />
      <CouncilSpecialitiesTableLink councilId={councilSpeciality.council.id} />
      <CouncilLink id={councilSpeciality.councilId} />
      <ScientificSpecialityLink
        id={councilSpeciality.specialityScienceBranch.scientificSpeciality.id}
      />
      <ScienceBranchLink
        id={councilSpeciality.specialityScienceBranch.scienceBranch.id}
      />
    </CouncilSpecialityCard>
  );
};
