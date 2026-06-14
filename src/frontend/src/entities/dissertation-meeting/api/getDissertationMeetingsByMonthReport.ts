import { getAxiosInstance } from "@/shared";

export interface GetDissertationMeetingsByMonthReport {
  councilId: string;
  startDateTime?: string;
  endDateTime?: string;
}

export const getDissertationMeetingsByMonthReport = async (
  request: GetDissertationMeetingsByMonthReport,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(
    "/dissertation-meetings/count-by-month-report",
    { params: request, responseType: "blob" },
  );

  return new Blob([response.data]);
};
