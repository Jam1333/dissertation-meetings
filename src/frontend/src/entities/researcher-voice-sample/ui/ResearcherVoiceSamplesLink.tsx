import { LinkButton } from "@/shared";

interface ResearcherVoiceSamplesLinkProps {
  researcherId: string;
}

export const ResearcherVoiceSamplesLink = ({
  researcherId,
}: ResearcherVoiceSamplesLinkProps) => {
  return (
    <LinkButton
      title="Примеры голоса исследователя"
      href={`/researcher-voice-samples?researcherId=${researcherId}`}
    />
  );
};
