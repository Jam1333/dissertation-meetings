import { LinkButton } from "@/shared";

interface UpdateDissertationMeetingDocumentLinkProps {
  id: string;
}

export const UpdateDissertationMeetingDocumentLink = ({
  id,
}: UpdateDissertationMeetingDocumentLinkProps) => {
  return (
    <LinkButton
      title="Изменить"
      href={`/dissertation-meeting-documents/${id}/update`}
      color="info"
    />
  );
};
