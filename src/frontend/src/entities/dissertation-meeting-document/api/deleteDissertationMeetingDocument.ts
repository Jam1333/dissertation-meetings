import { getAxiosInstance } from "@/shared"

export const deleteDissertationMeetingDocument = async (id: string) => {
    const axiosInstance = await getAxiosInstance();

    await axiosInstance.delete(`/dissertation-meeting-documents/${id}`);
}