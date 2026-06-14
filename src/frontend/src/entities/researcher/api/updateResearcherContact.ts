import { getAxiosInstance } from "@/shared";

export interface UpdateResearcherContactRequest {
  phoneNumber?: string;
  address?: string;
}

export const updateResearcherContact = async (
  id: string,
  request: UpdateResearcherContactRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/researchers/${id}/contact`, request);
};
