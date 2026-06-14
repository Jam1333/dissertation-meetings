import { getAxiosInstance } from "@/shared";

export interface CreateSpecialityScienceBranchRequest {
  scientificSpecialityId: string;
  scienceBranchId: string;
}

export const createSpecialityScienceBranch = async (
  request: CreateSpecialityScienceBranchRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.post<string>(
    "/speciality-science-branches",
    request,
  );

  return response.data;
};
