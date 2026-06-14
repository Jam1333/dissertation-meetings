import { getAxiosInstance, PagedList } from "@/shared";
import { ScienceField } from "../model/types";

export interface GetAllScienceFieldsRequest {
  page: number;
  pageSize: number;
  searchTerm?: string;
  includeScientificSpecialitiesGroups?: boolean;
  ignoreIrrelevant?: boolean;
}

export const getAllScienceFields = async (
  request: GetAllScienceFieldsRequest
) => {
  const axiosInstance = await getAxiosInstance();

  const response = await axiosInstance.get<PagedList<ScienceField>>(
    "/science-fields",
    { params: request }
  );

  return response.data;
};
