import {
  Researcher,
  ResearchersTableLink,
  ResearcherVoiceSamplesLink,
  ResearhcerCard,
} from "@/entities";
import {
  DeleteResearcherButton,
  ToggleResearcherIrrelevantButton,
  UpdateResearcherContactLink,
  UpdateResearcherInformationLink,
} from "@/features";

interface ResearcherProfileProps {
  researcher: Researcher;
}

export const ResearcherProfile = ({ researcher }: ResearcherProfileProps) => {
  return (
    <>
      <ResearhcerCard researcher={researcher}>
        <UpdateResearcherInformationLink id={researcher.id} />
        <UpdateResearcherContactLink id={researcher.id} />
        <DeleteResearcherButton id={researcher.id} />
        <ToggleResearcherIrrelevantButton id={researcher.id} />
        <ResearchersTableLink />
        <ResearcherVoiceSamplesLink researcherId={researcher.id} />
      </ResearhcerCard>
    </>
  );
};
