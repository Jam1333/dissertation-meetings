import { LinkButton } from "@/shared";

interface ExpertLinkProps {
  id: string;
}

export const ExpertLink = ({ id }: ExpertLinkProps) => {
  return (
    <>
      <LinkButton title="Эксперт" href={`/experts/${id}`} />
    </>
  );
};
