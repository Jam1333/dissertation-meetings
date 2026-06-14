import { LinkButton } from "@/shared";

interface ApplicantDocumentLinkProps {
  id: string;
}

export const ApplicantDocumentLink = ({ id }: ApplicantDocumentLinkProps) => {
  return (
    <LinkButton
      title="Документ соискателя"
      href={`/applicant-documents/${id}`}
    />
  );
};
