import { LinkButton } from "@/shared";

interface UpdateDissertationMeetingProps {
  id: string;
}

export const UpdateDissertationMeetingLink = ({
  id,
}: UpdateDissertationMeetingProps) => {
  return (
    <LinkButton
      title="Изменить"
      href={`/dissertation-meetings/${id}/update`}
      color="info"
    />
  );
};
