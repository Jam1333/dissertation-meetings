"use server";

import {
  getCouncilAbsentReport,
  GetCouncilAbsentReportRequest,
} from "@/entities";
import { errorToProblemDetails } from "@/shared";

export const downloadCouncilAbsentReportAction = async (
  id: string,
  request: GetCouncilAbsentReportRequest,
) => {
  let file: Blob;

  console.log(request);

  try {
    file = await getCouncilAbsentReport(id, request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  return file;
};
