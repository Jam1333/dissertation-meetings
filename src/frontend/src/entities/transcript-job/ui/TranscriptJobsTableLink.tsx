import { LinkButton } from "@/shared";

interface TranscriptJobsTableLinkProps {
  dissertationMeetingId: string;
}

export const TranscriptJobsTableLink = ({
  dissertationMeetingId,
}: TranscriptJobsTableLinkProps) => {
  return (
    <LinkButton
      title="Стенограммы"
      href={`/transcript-jobs?dissertationMeetingId=${dissertationMeetingId}`}
    />
  );
};
