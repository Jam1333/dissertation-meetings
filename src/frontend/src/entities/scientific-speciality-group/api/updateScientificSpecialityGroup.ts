import { getAxiosInstance } from "@/shared";

export interface UpdateScientificSpecialityGroupRequest {
  name: string;
}

export const updateScientificSpecialityGroup = async (
  id: string,
  request: UpdateScientificSpecialityGroupRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/scientific-specialities-groups/${id}`, request);
};
