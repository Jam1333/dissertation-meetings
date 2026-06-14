import { getAxiosInstance } from "@/shared";

export interface UpdateApplicantRequest {
  degree: string;
}

export const updateApplicant = async (
  id: string,
  request: UpdateApplicantRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/applicants/${id}`, request);
};
