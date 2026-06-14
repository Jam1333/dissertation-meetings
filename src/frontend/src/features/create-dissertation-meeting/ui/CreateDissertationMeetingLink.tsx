import { LinkButton } from "@/shared";

interface CreateDissertationMeetingLinkProps {
  councilSpecialityId: string;
}

export const CreateDissertationMeetingLink = ({
  councilSpecialityId,
}: CreateDissertationMeetingLinkProps) => {
  return (
    <LinkButton
      title="Создать"
      href={`/dissertation-meetings/create?councilSpecialityId=${councilSpecialityId}`}
      color="info"
    />
  );
};
