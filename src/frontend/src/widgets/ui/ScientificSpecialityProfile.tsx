import {
  ScientificSpeciality,
  ScientificSpecialityCard,
  ScientificSpecialityGroupLink,
} from "@/entities";
import {
  DeleteScientificSpecialityButton,
  ToggleScientificSpecialityIrrelevantButton,
  UpdateScientificSpecialityLink,
} from "@/features";

interface ScientificSpecialityProfile {
  scientificSpeciality: ScientificSpeciality;
}

export const ScientificSpecialityProfile = ({
  scientificSpeciality,
}: ScientificSpecialityProfile) => {
  return (
    <>
      <ScientificSpecialityCard scientificSpeciality={scientificSpeciality}>
        <UpdateScientificSpecialityLink id={scientificSpeciality.id} />
        <DeleteScientificSpecialityButton
          scientificSpeciality={scientificSpeciality}
        />
        <ToggleScientificSpecialityIrrelevantButton
          scientificSpeciality={scientificSpeciality}
        />
        <ScientificSpecialityGroupLink
          id={scientificSpeciality.scientificSpecialitiesGroupId}
        />
      </ScientificSpecialityCard>
    </>
  );
};
