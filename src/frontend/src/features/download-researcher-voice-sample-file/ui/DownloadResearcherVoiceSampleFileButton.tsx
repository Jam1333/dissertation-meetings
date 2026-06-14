"use client";

import { ResearcherVoiceSample } from "@/entities";
import { DownloadFileButton } from "@/shared";
import { downloadResearcherVoiceSampleFileAction } from "../api/downloadResearcherVoiceSampleFileAction";

interface DownloadResearcherVoiceSampleFileButtonProps {
  researcherVoiceSample: ResearcherVoiceSample;
}

export const DownloadResearcherVoiceSampleFileButton = ({
  researcherVoiceSample,
}: DownloadResearcherVoiceSampleFileButtonProps) => {
  return (
    <DownloadFileButton
      fileName={researcherVoiceSample.fileName}
      action={() =>
        downloadResearcherVoiceSampleFileAction(researcherVoiceSample.id)
      }
    />
  );
};
