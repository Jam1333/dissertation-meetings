import {
  DissertationMeetingDocument,
  DissertationMeetingDocumentCard,
  DissertationMeetingDocumentsLink,
  DissertationMeetingLink,
} from "@/entities";
import {
  DeleteDissertationMeetingDocumentButton,
  DownloadDissertationMeetingDocumentFileButton,
  ToggleDissertationMeetingDocumentIrrelevantButton,
  UpdateDissertationMeetingDocumentLink,
} from "@/features";

interface DissertationMeetingDocumentProfileProps {
  dissertationMeetingDocument: DissertationMeetingDocument;
}

export const DissertationMeetingDocumentProfile = ({
  dissertationMeetingDocument,
}: DissertationMeetingDocumentProfileProps) => {
  return (
    <DissertationMeetingDocumentCard
      dissertationMeetingDocument={dissertationMeetingDocument}
    >
      <UpdateDissertationMeetingDocumentLink
        id={dissertationMeetingDocument.id}
      />
      <DownloadDissertationMeetingDocumentFileButton
        dissertationMeetingDocument={dissertationMeetingDocument}
      />
      <ToggleDissertationMeetingDocumentIrrelevantButton
        dissertationMeetingDocument={dissertationMeetingDocument}
      />
      <DeleteDissertationMeetingDocumentButton
        dissertationMeetingDocument={dissertationMeetingDocument}
      />
      <DissertationMeetingDocumentsLink
        dissertationMeetingId={
          dissertationMeetingDocument.dissertationMeetingId
        }
      />
      <DissertationMeetingLink
        id={dissertationMeetingDocument.dissertationMeetingId}
      />
    </DissertationMeetingDocumentCard>
  );
};
