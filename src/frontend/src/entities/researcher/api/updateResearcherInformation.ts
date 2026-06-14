import { getAxiosInstance } from "@/shared";

export interface UpdateResearcherInformationRequest {
  name: string;
  surname: string;
  patronymic: string;
}

export const updateResearcherInformation = async (
  id: string,
  request: UpdateResearcherInformationRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/researchers/${id}/information`, request);
};
