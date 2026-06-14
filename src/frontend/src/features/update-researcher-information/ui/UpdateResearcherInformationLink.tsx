import { LinkButton } from "@/shared";

interface UpdateResearcherInformationLinkProps {
  id: string;
}

export const UpdateResearcherInformationLink = ({
  id,
}: UpdateResearcherInformationLinkProps) => {
  return (
    <LinkButton
      title="Обновить информацию"
      color="info"
      href={`/researchers/${id}/update-information`}
    />
  );
};
