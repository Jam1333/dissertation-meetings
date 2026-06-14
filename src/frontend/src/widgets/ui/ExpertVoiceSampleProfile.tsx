import {
  ExpertLink,
  ExpertVoiceSample,
  ExpertVoiceSampleCard,
} from "@/entities";
import {
  DeleteExpertVoiceSampleButton,
  DownloadExpertVoiceSampleFileButton,
  ToggleExpertVoiceSampleIrrelevantButton,
} from "@/features";

interface ExpertVoiceSampleProfileProps {
  expertVoiceSample: ExpertVoiceSample;
}

export const ExpertVoiceSampleProfile = ({
  expertVoiceSample,
}: ExpertVoiceSampleProfileProps) => {
  return (
    <>
      <ExpertVoiceSampleCard expertVoiceSample={expertVoiceSample}>
        <DownloadExpertVoiceSampleFileButton
          expertVoiceSample={expertVoiceSample}
        />
        <DeleteExpertVoiceSampleButton expertVoiceSample={expertVoiceSample} />
        <ToggleExpertVoiceSampleIrrelevantButton id={expertVoiceSample.id} />
        <ExpertLink id={expertVoiceSample.expertId} />
      </ExpertVoiceSampleCard>
    </>
  );
};
