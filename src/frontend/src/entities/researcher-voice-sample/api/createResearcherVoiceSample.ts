import { getAxiosInstance } from "@/shared";

export interface CreateResearcherVoiceSampleRequest {
  researcherId: string;
  file: Blob;
}

export const createResearcherVoiceSample = async ({
  researcherId,
  file,
}: CreateResearcherVoiceSampleRequest) => {
  const axiosInstance = await getAxiosInstance();

  const formData = new FormData();

  formData.append("ResearcherId", researcherId);
  formData.append("File", file);

  const response = await axiosInstance.post<string>(
    "/researcher-voice-samples",
    formData,
    {
      headers: { "Content-Type": "multipart/form-data" },
    },
  );

  return response.data;
};
