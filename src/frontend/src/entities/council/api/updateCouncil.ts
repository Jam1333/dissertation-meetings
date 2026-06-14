import { getAxiosInstance } from "@/shared";

export interface UpdateCouncilRequest {
  cipher: string;
  name: string;
  address: string;
}

export const updateCouncil = async (
  id: string,
  request: UpdateCouncilRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/councils/${id}`, request);
};
