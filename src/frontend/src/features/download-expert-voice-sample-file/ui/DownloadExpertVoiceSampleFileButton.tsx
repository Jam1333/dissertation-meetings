"use client";

import { ExpertVoiceSample } from "@/entities";
import { DownloadFileButton } from "@/shared";
import { downloadExpertVoiceSampleFileAction } from "../api/downloadExpertVoiceSampleFileAction";

interface DownloadExpertVoiceSampleFileButtonProps {
  expertVoiceSample: ExpertVoiceSample;
}

export const DownloadExpertVoiceSampleFileButton = ({
  expertVoiceSample,
}: DownloadExpertVoiceSampleFileButtonProps) => {
  return (
    <DownloadFileButton
      action={() => downloadExpertVoiceSampleFileAction(expertVoiceSample.id)}
      fileName={expertVoiceSample.fileName}
    />
  );
};
