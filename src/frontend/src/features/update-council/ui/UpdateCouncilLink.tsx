import { LinkButton } from "@/shared";

interface UpdateCouncilLinkProps {
  id: string;
}

export const UpdateCouncilLink = ({ id }: UpdateCouncilLinkProps) => {
  return (
    <>
      <LinkButton
        title="Изменить"
        color="info"
        href={`/councils/${id}/update`}
      />
    </>
  );
};
