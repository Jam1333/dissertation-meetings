import {
  ResearcherLink,
  ResearcherVoiceSample,
  ResearcherVoiceSampleCard,
  ResearcherVoiceSamplesLink,
} from "@/entities";
import {
  DeleteResearcherVoiceSampleButton,
  DownloadResearcherVoiceSampleFileButton,
  ToggleResearcherVoiceSampleIrrelevantButton,
} from "@/features";

interface ResearcherVoiceSampleProfileProps {
  researcherVoiceSample: ResearcherVoiceSample;
}

export const ResearcherVoiceSampleProfile = ({
  researcherVoiceSample,
}: ResearcherVoiceSampleProfileProps) => {
  return (
    <ResearcherVoiceSampleCard researcherVoiceSample={researcherVoiceSample}>
      <DownloadResearcherVoiceSampleFileButton
        researcherVoiceSample={researcherVoiceSample}
      />
      <ToggleResearcherVoiceSampleIrrelevantButton
        researcherVoiceSample={researcherVoiceSample}
      />
      <DeleteResearcherVoiceSampleButton
        researcherVoiceSample={researcherVoiceSample}
      />
      <ResearcherVoiceSamplesLink
        researcherId={researcherVoiceSample.researcherId}
      />
      <ResearcherLink id={researcherVoiceSample.researcherId} />
    </ResearcherVoiceSampleCard>
  );
};
