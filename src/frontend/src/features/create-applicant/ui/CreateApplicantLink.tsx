import { LinkButton } from "@/shared";

interface CreateApplicantLinkProps {
  researcherId: string;
}

export const CreateApplicantLink = ({
  researcherId,
}: CreateApplicantLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/applicants/create?researcherId=${researcherId}`}
      color="info"
    />
  );
};
