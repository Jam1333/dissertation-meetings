import { LinkButton } from "@/shared";

interface UpdateExpertInformationLinkProps {
  id: string;
}

export const UpdateExpertInformationLink = ({
  id,
}: UpdateExpertInformationLinkProps) => {
  return (
    <LinkButton
      title="Обновить информацию"
      color="info"
      href={`/experts/${id}/update-information`}
    />
  );
};
