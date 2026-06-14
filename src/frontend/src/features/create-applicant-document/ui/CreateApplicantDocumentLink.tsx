import { LinkButton } from "@/shared";

interface CreateApplicantDocumentLinkProps {
  applicantId: string;
}

export const CreateApplicantDocumentLink = ({
  applicantId,
}: CreateApplicantDocumentLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/applicant-documents/create?applicantId=${applicantId}`}
      color="info"
    />
  );
};
