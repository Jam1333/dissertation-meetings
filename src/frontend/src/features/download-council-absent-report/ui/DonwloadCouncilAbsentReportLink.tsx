import { LinkButton } from "@/shared";

interface DownloadCouncilAbsentReportLinkProps {
  id: string;
}

export const DownloadCouncilAbsentReportLink = ({
  id,
}: DownloadCouncilAbsentReportLinkProps) => {
  return (
    <LinkButton
      title="Создать отчет по прогуливающим"
      href={`/councils/${id}/absent-report`}
      color="info"
    />
  );
};
