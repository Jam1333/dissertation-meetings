import { getAxiosInstance } from "@/shared";

export interface GetDissertationMeetingCountByMonthReportRequest {
  councilId?: string;
  startDateTime?: string;
  endDateTime?: string;
  ignoreIrrelevant?: boolean;
}

export const getDissertationMeetingCountByMonthReport = async (
  request: GetDissertationMeetingCountByMonthReportRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(
    "/dissertation-meetings/count-by-month-report",
    { params: request, responseType: "arraybuffer" },
  );

  return new Blob([response.data]);
};
