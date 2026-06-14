import { LinkButton } from "@/shared";

interface UpdateApplicantDocumentLinkProps {
  id: string;
}

export const UpdateApplicantDocumentLink = ({
  id,
}: UpdateApplicantDocumentLinkProps) => {
  return (
    <LinkButton
      title="Изменить"
      href={`/applicant-documents/${id}/update`}
      color="info"
    />
  );
};
