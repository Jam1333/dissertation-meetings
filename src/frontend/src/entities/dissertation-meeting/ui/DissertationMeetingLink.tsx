import { LinkButton } from "@/shared";

interface DissertationMeetingLinkProps {
  id: string;
}

export const DissertationMeetingLink = ({
  id,
}: DissertationMeetingLinkProps) => {
  return <LinkButton title="Заседание" href={`/dissertation-meetings/${id}`} />;
};
