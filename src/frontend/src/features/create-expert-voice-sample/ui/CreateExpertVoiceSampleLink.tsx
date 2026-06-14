import { LinkButton } from "@/shared";

interface CreateExpertVoiceSampleLinkProps {
  expertId: string;
}

export const CreateExpertVoiceSampleLink = ({
  expertId,
}: CreateExpertVoiceSampleLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/expert-voice-samples/create?expertId=${expertId}`}
      color="info"
    />
  );
};
