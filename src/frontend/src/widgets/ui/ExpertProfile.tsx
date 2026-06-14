import { Expert, ExpertCard, ExpertsTableLink } from "@/entities";
import {
  DeleteExpertButton,
  ToggleExpertIrrelevantButton,
  UpdateExpertContactLink,
  UpdateExpertInformationLink,
} from "@/features";

interface ExpertProfileProps {
  expert: Expert;
}

export const ExpertProfile = ({ expert }: ExpertProfileProps) => {
  return (
    <>
      <ExpertCard expert={expert}>
        <UpdateExpertInformationLink id={expert.id} />
        <UpdateExpertContactLink id={expert.id} />
        <DeleteExpertButton id={expert.id} />
        <ToggleExpertIrrelevantButton id={expert.id} />
        <ExpertsTableLink />
      </ExpertCard>
    </>
  );
};
