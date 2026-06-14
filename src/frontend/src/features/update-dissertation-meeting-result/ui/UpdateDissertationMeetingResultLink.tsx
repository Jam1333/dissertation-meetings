import { LinkButton } from "@/shared";

interface UpdateDissertationMeetingResultLinkProps {
  id: string;
}

export const UpdateDissertationMeetingResultLink = ({
  id,
}: UpdateDissertationMeetingResultLinkProps) => {
  return (
    <LinkButton
      title="Изменить результат"
      href={`/dissertation-meeting-results/${id}/update`}
      color="info"
    />
  );
};
