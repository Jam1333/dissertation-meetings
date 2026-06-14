import { getAxiosInstance } from "@/shared";

export interface UpdateScienceBranchRequest {
  name: string;
}

export const updateScienceBranch = async (
  id: string,
  request: UpdateScienceBranchRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/science-branches/${id}`, request);
};
