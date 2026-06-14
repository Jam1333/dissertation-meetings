import {
  Researcher,
  ResearcherLink,
  ResearcherVoiceSample,
  ResearcherVoiceSamplesTable,
} from "@/entities";
import { CreateResearcherVoiceSampleLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface ResearcherVoiceSamplesListProps {
  researcher: Researcher;
  researcherVoiceSamples: PagedList<ResearcherVoiceSample>;
}

export const ResearcherVoiceSamplesList = ({
  researcher,
  researcherVoiceSamples,
}: ResearcherVoiceSamplesListProps) => {
  return (
    <>
      <SearchBar
        title={`Примеры голоса исследователя (${researcher.fullName})`}
      >
        <CreateResearcherVoiceSampleLink researcherId={researcher.id} />
        <ResearcherLink id={researcher.id} />
      </SearchBar>
      <ResearcherVoiceSamplesTable
        researcherVoiceSamples={researcherVoiceSamples}
      />
    </>
  );
};
