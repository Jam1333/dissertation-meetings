import { LinkButton } from "@/shared";

interface CouncilSpecialitiesTableLink {
  councilId: string;
}

export const CouncilSpecialitiesTableLink = ({
  councilId,
}: CouncilSpecialitiesTableLink) => {
  return (
    <LinkButton
      title="Направления диссертационного совета"
      href={`/council-specialities?councilId=${councilId}`}
    />
  );
};
