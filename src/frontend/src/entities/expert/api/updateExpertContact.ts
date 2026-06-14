import { getAxiosInstance } from "@/shared";

export interface UpdateExpertContactRequest {
  phoneNumber?: string;
  address?: string;
}

export const updateExpertContact = async (
  id: string,
  request: UpdateExpertContactRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/experts/${id}/contact`, request);
};
