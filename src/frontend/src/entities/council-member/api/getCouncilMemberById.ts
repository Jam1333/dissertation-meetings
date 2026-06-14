import { getAxiosInstance } from "@/shared";
import { CouncilMember } from "../model/types";

export const getCouncilMemberById = async (id: string) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<CouncilMember>(`/council-members/${id}`);

  return response.data;
};
