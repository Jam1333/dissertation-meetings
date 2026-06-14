import {
  ScienceFieldLink,
  ScientificSpecialityGroup,
  ScientificSpecialityGroupCard,
} from "@/entities";
import {
  DeleteScientificSpecialityGroupButton,
  ToggleScientificSpecialityGroupIrrelevantButton,
  UpdateScientificSpecialityGroupLink,
} from "@/features";

interface ScientificSpecialityGroupProfileProps {
  scientificSpecialityGroup: ScientificSpecialityGroup;
}

export const ScientificSpecialityGroupProfile = ({
  scientificSpecialityGroup,
}: ScientificSpecialityGroupProfileProps) => {
  return (
    <>
      <ScientificSpecialityGroupCard
        scientificSpecialityGroup={scientificSpecialityGroup}
      >
        <UpdateScientificSpecialityGroupLink
          id={scientificSpecialityGroup.id}
        />
        <DeleteScientificSpecialityGroupButton
          scientificSpecialityGroup={scientificSpecialityGroup}
        />
        <ToggleScientificSpecialityGroupIrrelevantButton
          scientificSpecialityGroup={scientificSpecialityGroup}
        />
        <ScienceFieldLink id={scientificSpecialityGroup.scienceFieldId} />
      </ScientificSpecialityGroupCard>
    </>
  );
};
