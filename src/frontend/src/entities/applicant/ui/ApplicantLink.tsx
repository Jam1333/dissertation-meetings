import { LinkButton } from "@/shared";

interface ApplicantLinkProps {
  id: string;
}

export const ApplicantLink = ({ id }: ApplicantLinkProps) => {
  return <LinkButton title="Соискатель" href={`/applicants/${id}`} />;
};
