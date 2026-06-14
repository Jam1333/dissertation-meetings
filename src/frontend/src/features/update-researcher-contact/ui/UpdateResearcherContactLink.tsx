import { LinkButton } from "@/shared";

interface UpdateResearcherContactLinkProps {
  id: string;
}

export const UpdateResearcherContactLink = ({
  id,
}: UpdateResearcherContactLinkProps) => {
  return (
    <LinkButton
      title="Обновить контакты"
      color="info"
      href={`/researchers/${id}/update-contact`}
    />
  );
};
