import { LinkButton } from "@/shared";

interface CreateSpecialityScienceBranchLinkProps {
  scientificSpecialityId: string;
}

export const CreateSpecialityScienceBranchLink = ({
  scientificSpecialityId,
}: CreateSpecialityScienceBranchLinkProps) => {
  return (
    <LinkButton
      title="Добавить"
      href={`/speciality-science-branches/create?scientificSpecialityId=${scientificSpecialityId}`}
    />
  );
};
