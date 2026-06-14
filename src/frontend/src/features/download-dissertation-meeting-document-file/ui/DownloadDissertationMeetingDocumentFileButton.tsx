"use client";

import { DissertationMeetingDocument } from "@/entities";
import { DownloadFileButton } from "@/shared";
import { downloadDissertationMeetingDocumentFileAction } from "../api/downloadDissertationMeetingDocumentFileAction";

interface DownloadDissertationMeetingDocumentFileButtonProps {
  dissertationMeetingDocument: DissertationMeetingDocument;
}

export const DownloadDissertationMeetingDocumentFileButton = ({
  dissertationMeetingDocument,
}: DownloadDissertationMeetingDocumentFileButtonProps) => {
  return (
    <DownloadFileButton
      action={() =>
        downloadDissertationMeetingDocumentFileAction(
          dissertationMeetingDocument.id,
        )
      }
      fileName={dissertationMeetingDocument.fileName}
    />
  );
};
