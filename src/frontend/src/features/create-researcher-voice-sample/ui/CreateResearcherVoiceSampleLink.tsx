import { LinkButton } from "@/shared";

interface CreateResearcherVoiceSampleLinkProps {
  researcherId: string;
}

export const CreateResearcherVoiceSampleLink = ({
  researcherId,
}: CreateResearcherVoiceSampleLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/researcher-voice-samples/create?researcherId=${researcherId}`}
      color="info"
    />
  );
};
