import {
  ScienceField,
  ScienceFieldCard,
  ScienceFieldsTableLink,
} from "@/entities";
import {
  DeleteScienceFieldButton,
  ToggleScienceFieldIrrelevantButton,
  UpdateScienceFieldLink,
} from "@/features";

interface ScienceFieldProfileProps {
  scienceField: ScienceField;
}

export const ScienceFieldProfile = ({
  scienceField,
}: ScienceFieldProfileProps) => {
  return (
    <>
      <ScienceFieldCard scienceField={scienceField}>
        <UpdateScienceFieldLink id={scienceField.id} />
        <DeleteScienceFieldButton id={scienceField.id} />
        <ToggleScienceFieldIrrelevantButton id={scienceField.id} />
        <ScienceFieldsTableLink />
      </ScienceFieldCard>
    </>
  );
};
