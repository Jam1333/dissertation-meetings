import { LinkButton } from "@/shared";

interface CreateDissertationMeetingResultLinkProps {
  dissertationMeetingId: string;
}

export const CreateDissertationMeetingResultLink = ({
  dissertationMeetingId,
}: CreateDissertationMeetingResultLinkProps) => {
  return (
    <LinkButton
      title="Создать результат"
      href={`/dissertation-meeting-results/create?dissertationMeetingId=${dissertationMeetingId}`}
      color="info"
    />
  );
};
