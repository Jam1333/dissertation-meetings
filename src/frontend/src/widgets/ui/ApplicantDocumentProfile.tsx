import {
  ApplicantDocument,
  ApplicantDocumentCard,
  ApplicantLink,
} from "@/entities";
import {
  DeleteApplicantDocumentButton,
  DownloadApplicantDocumentFileButton,
  ToggleApplicantDocumentIrrelevantButton,
  UpdateApplicantDocumentLink,
} from "@/features";

interface ApplicantDocumentProfileProps {
  applicantDocument: ApplicantDocument;
}

export const ApplicantDocumentProfile = ({
  applicantDocument,
}: ApplicantDocumentProfileProps) => {
  return (
    <ApplicantDocumentCard applicantDocument={applicantDocument}>
      <UpdateApplicantDocumentLink id={applicantDocument.id} />
      <DownloadApplicantDocumentFileButton
        applicantDocument={applicantDocument}
      />
      <ToggleApplicantDocumentIrrelevantButton
        applicantDocument={applicantDocument}
      />
      <DeleteApplicantDocumentButton applicantDocument={applicantDocument} />
      <ApplicantLink id={applicantDocument.applicantId} />
    </ApplicantDocumentCard>
  );
};
