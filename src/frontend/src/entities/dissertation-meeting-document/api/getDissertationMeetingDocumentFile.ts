import { getAxiosInstance } from "@/shared";

export const getDissertationMeetingDocumentFile = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get(
    `/dissertation-meeting-documents/${id}/file`,
    { responseType: "arraybuffer" },
  );

  return new Blob([response.data]);
};
