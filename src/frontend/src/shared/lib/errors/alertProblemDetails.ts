import { ProblemDetails } from "@/shared/model/error";

export const alertProblemDetails = (problemDetails: ProblemDetails) => {
    alert(`${problemDetails.status}: ${problemDetails.detail}`);
}