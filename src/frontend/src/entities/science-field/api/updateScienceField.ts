import { getAxiosInstance } from "@/shared";

export interface UpdateScienceFieldRequest {
  id: string;
  name: string;
}

export const updateScienceField = async (
  request: UpdateScienceFieldRequest
) => {
  const axiosInstance = await getAxiosInstance();

  await axiosInstance.put(`/science-fields/${request.id}`, {
    name: request.name,
  });
};
