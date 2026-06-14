import { LinkButton } from "@/shared";

interface CreateCouncilSpecialityLinkProps {
  councilId: string;
}

export const CreateCouncilSpecialityLink = ({
  councilId,
}: CreateCouncilSpecialityLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/council-specialities/create?councilId=${councilId}`}
      color="info"
    />
  );
};
