"use client";

import { DownloadFileButton } from "@/shared";
import { downloadTranscriptJobFile } from "../api/downloadTranscriptJobFileAction";

interface DownloadTranscriptJobFileButtonProps {
  id: string;
  isDebug?: boolean;
}

export const DownloadTranscriptJobFileButton = ({
  id,
  isDebug,
}: DownloadTranscriptJobFileButtonProps) => {
  return (
    <DownloadFileButton
      title={"Скачать стенограмму" + (isDebug ? " (debug)" : "")}
      action={() => downloadTranscriptJobFile(id, isDebug === true)}
      fileName={"transcript" + (isDebug ? "_debug" : "") + ".docx"}
    />
  );
};
