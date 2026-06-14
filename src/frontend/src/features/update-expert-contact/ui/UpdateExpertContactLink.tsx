import { LinkButton } from "@/shared";

interface UpdateExpertContactLinkProps {
  id: string;
}

export const UpdateExpertContactLink = ({
  id,
}: UpdateExpertContactLinkProps) => {
  return (
    <LinkButton
      title="Обновить контакты"
      color="info"
      href={`/experts/${id}/update-contact`}
    />
  );
};
