import { LinkButton } from "@/shared";

interface CreateTranscriptJobLinkProps {
  dissertationMeetingId: string;
}

export const CreateTranscriptJobLink = ({
  dissertationMeetingId,
}: CreateTranscriptJobLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/transcript-jobs/create?dissertationMeetingId=${dissertationMeetingId}`}
      color="info"
    />
  );
};
