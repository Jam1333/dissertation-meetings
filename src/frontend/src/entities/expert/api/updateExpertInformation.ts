import { getAxiosInstance } from "@/shared";

export interface UpdateExpertInformationRequest {
  name: string;
  surname: string;
  patronymic: string;
  degree?: string;
}

export const updateExpertInformation = async (
  id: string,
  request: UpdateExpertInformationRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/experts/${id}/information`, request);
};
