import {
  getDissertationMeetingCountByMonthReport,
  GetDissertationMeetingCountByMonthReportRequest,
} from "@/entities";
import { errorToProblemDetails } from "@/shared";

export const downloadDissertationMeetingCountByMonthReportAction = async (
  request: GetDissertationMeetingCountByMonthReportRequest,
) => {
  let file: Blob;

  try {
    file = await getDissertationMeetingCountByMonthReport(request);
  } catch (error) {
    return errorToProblemDetails(error);
  }

  return file;
};
