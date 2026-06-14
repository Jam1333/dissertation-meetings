"use client";

import { DissertationMeetingDocument } from "../model/types";
import { ReactNode } from "react";
import { BaseCard, CardRow } from "@/shared";
import { WorkHistory, EditDocument, FileDownload } from "@mui/icons-material";

interface DissertationMeetingDocumentCardProps {
  dissertationMeetingDocument: DissertationMeetingDocument;
  children?: ReactNode;
}

export const DissertationMeetingDocumentCard = ({
  dissertationMeetingDocument,
  children,
}: DissertationMeetingDocumentCardProps) => {
  return (
    <>
      <BaseCard
        avatar={<WorkHistory fontSize="large" />}
        title="Документ заседания"
        features={children}
        entity={dissertationMeetingDocument}
      >
        {/* Researcher Row */}
        <CardRow
          title="Название документа"
          value={dissertationMeetingDocument.documentName}
          avatar={<EditDocument />}
          isIndex
        />
        {/* Degree Row */}
        <CardRow
          title="Файл"
          value={dissertationMeetingDocument.fileName}
          avatar={<FileDownload />}
        />
      </BaseCard>
    </>
  );
};
