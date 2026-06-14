import { getAxiosInstance } from "@/shared";

export interface CreateExpertVoiceSampleRequest {
  expertId: string;
  file: Blob;
}

export const createExpertVoiceSample = async ({
  expertId,
  file,
}: CreateExpertVoiceSampleRequest) => {
  const axiosInstance = await getAxiosInstance();

  const formData = new FormData();

  formData.append("ExpertId", expertId);
  formData.append("File", file);

  const response = await axiosInstance.post<string>("/expert-voice-samples", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  });

  return response.data;
};
