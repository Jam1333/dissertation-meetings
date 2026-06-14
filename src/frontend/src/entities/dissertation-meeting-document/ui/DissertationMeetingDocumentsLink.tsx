import { LinkButton } from "@/shared";

interface DissertationMeetingDocumentsLinkProps {
  dissertationMeetingId: string;
}

export const DissertationMeetingDocumentsLink = ({
  dissertationMeetingId,
}: DissertationMeetingDocumentsLinkProps) => {
  return (
    <LinkButton
      title="Документы заседания"
      href={`/dissertation-meeting-documents?dissertationMeetingId=${dissertationMeetingId}`}
    />
  );
};
