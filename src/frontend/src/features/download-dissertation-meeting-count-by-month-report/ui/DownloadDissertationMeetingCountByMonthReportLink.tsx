import { LinkButton } from "@/shared";

interface DownloadDissertationMeetingCountByMonthReportLinkProps {
  councilId: string;
}

export const DownloadDissertationMeetingCountByMonthReportLink = ({
  councilId,
}: DownloadDissertationMeetingCountByMonthReportLinkProps) => {
  return (
    <LinkButton
      title="Создать отчет по заседаниям за месяц"
      href={`/councils/${councilId}/meeting-count-by-month-report`}
      color="info"
    />
  );
};
