"use client";

import { ApplicantDocument } from "@/entities";
import { DownloadFileButton } from "@/shared";
import { getApplicantDocumentFileAction } from "../api/getApplicantDocumentFileAction";

interface DownloadApplicantDocumentFileButtonProps {
  applicantDocument: ApplicantDocument;
}

export const DownloadApplicantDocumentFileButton = ({
  applicantDocument,
}: DownloadApplicantDocumentFileButtonProps) => {
  return (
    <DownloadFileButton
      action={() => getApplicantDocumentFileAction(applicantDocument.id)}
      fileName={applicantDocument.fileName}
    />
  );
};
