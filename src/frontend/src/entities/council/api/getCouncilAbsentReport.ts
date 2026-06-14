import { getAxiosInstance } from "@/shared";

export interface GetCouncilAbsentReportRequest {
  startDateTime?: string;
  endDateTime?: string;
  ignoreIrrelevant?: boolean;
}

export const getCouncilAbsentReport = async (
  id: string,
  request: GetCouncilAbsentReportRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(`/councils/${id}/absent-report`, {
    params: request,
    responseType: "arraybuffer",
  });

  return new Blob([response.data]);
};
