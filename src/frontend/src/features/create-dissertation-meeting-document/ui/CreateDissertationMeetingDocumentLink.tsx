import { LinkButton } from "@/shared";

interface CreateDissertationMeetingDocumentLinkProps {
  dissertationMeetingId: string;
}

export const CreateDissertationMeetingDocumentLink = ({
  dissertationMeetingId,
}: CreateDissertationMeetingDocumentLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/dissertation-meeting-documents/create?dissertationMeetingId=${dissertationMeetingId}`}
      color="info"
    />
  );
};
