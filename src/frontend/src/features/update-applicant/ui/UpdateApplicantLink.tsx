import { LinkButton } from "@/shared";

interface UpdateApplicantLinkProps {
  id: string;
}

export const UpdateApplicantLink = ({ id }: UpdateApplicantLinkProps) => {
  return (
    <LinkButton
      title="Изменить"
      href={`/applicants/${id}/update`}
      color="info"
    />
  );
};
