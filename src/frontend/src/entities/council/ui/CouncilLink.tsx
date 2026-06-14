import { LinkButton } from "@/shared";

interface CouncilLinkProps {
  id: string;
}

export const CouncilLink = ({ id }: CouncilLinkProps) => {
  return (
    <>
      <LinkButton title="Диссертационный совет" href={`/councils/${id}`} />
    </>
  );
};
