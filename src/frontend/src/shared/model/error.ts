export interface ProblemDetails {
  status: number;
  type: string;
  title: string;
  detail: string;
  messages?: string[];
}

export const defaultProblemDetails: ProblemDetails = {
  status: 500,
  type: "https://tools.ietf.org/html/rfc7231#section-6.6.1",
  title: "Server Failure",
  detail: "Unexpected error occured",
};
