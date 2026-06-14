import { getAxiosInstance } from "@/shared";

export const toggleDissertationMeetingDocumentIrrelevant = async (
  id: string,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(
    `/dissertation-meeting-documents/${id}/toggle-irrelevant`,
  );
};
