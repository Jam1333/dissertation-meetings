import { defaultProblemDetails, ProblemDetails } from "@/shared/model/error";

// eslint-disable-next-line @typescript-eslint/no-explicit-any
export const errorToProblemDetails = (error: any): ProblemDetails => {
  console.log(error);

  if (!("response" in error && "data" in error.response)) {
    return defaultProblemDetails;
  }

  const errorResponse = error.response.data;

  if (!errorResponse) {
    return defaultProblemDetails;
  }

  if (
    "type" in errorResponse &&
    "title" in errorResponse &&
    "status" in errorResponse &&
    "detail" in errorResponse
  ) {
    return errorResponse as ProblemDetails;
  } else {
    return defaultProblemDetails;
  }
};
