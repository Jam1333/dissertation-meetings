import { BaseGetRequest, getAxiosInstance, PagedList } from "@/shared";
import { Council } from "../model/types";

export interface GetAllCouncilsRequest extends BaseGetRequest {
  searchTerm?: string;
}

export const getAllCouncils = async (request: GetAllCouncilsRequest) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<Council>>("/councils", {
    params: request,
  });

  return response.data;
};
