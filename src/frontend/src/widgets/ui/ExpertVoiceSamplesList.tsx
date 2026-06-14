import { ExpertVoiceSample, ExpertVoiceSamplesTable } from "@/entities";
import {
  CreateExpertVoiceSampleLink,
} from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface ExpertVoiceSamplesListProps {
  expertId: string;
  expertVoiceSamples: PagedList<ExpertVoiceSample>;
}

export const ExpertVoiceSamplesList = ({
  expertId,
  expertVoiceSamples,
}: ExpertVoiceSamplesListProps) => {
  return (
    <>
      <SearchBar title="Образцы голоса эксперта" excludeSearchBar>
        <CreateExpertVoiceSampleLink expertId={expertId} />
      </SearchBar>
      <ExpertVoiceSamplesTable expertVoiceSamples={expertVoiceSamples} />
    </>
  );
};
