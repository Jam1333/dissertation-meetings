"use client";

import { ApplicantDocument } from "../model/types";
import { ReactNode } from "react";
import { BaseCard, CardRow } from "@/shared";
import { DocumentScanner, FileCopy, DocumentScannerSharp } from "@mui/icons-material";

interface ApplicantDocumentCardProps {
  applicantDocument: ApplicantDocument;
  children?: ReactNode;
}

export const ApplicantDocumentCard = ({
  applicantDocument,
  children,
}: ApplicantDocumentCardProps) => {
  return (
    <>
      <BaseCard
        avatar={<DocumentScannerSharp fontSize="large" />}
        title="Документ соискателя"
        features={children}
        entity={applicantDocument}
      >
        {/* Document Name Row */}
        <CardRow
          title="Название документа"
          value={applicantDocument.documentName}
          avatar={<DocumentScanner />}
        />
        {/* File Row */}
        <CardRow
          title="Файл"
          value={applicantDocument.fileName}
          avatar={<FileCopy />}
        />
      </BaseCard>
    </>
  );
};
