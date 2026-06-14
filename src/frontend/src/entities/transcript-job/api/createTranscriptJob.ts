import { getAxiosInstance } from "@/shared";

export interface CreateTranscriptJobRequest {
  audio: Blob;
  withTextUpgrade: boolean;
  withSpeakerAssignation: boolean;
  dissertationMeetingId: string;
}

export const createTranscriptJob = async (
  request: CreateTranscriptJobRequest,
) => {
  const axiosInstance = await getAxiosInstance();

  const formData = new FormData();

  formData.append("Audio", request.audio);
  formData.append("WithTextUpgrade", request.withTextUpgrade.toString());
  formData.append(
    "WithSpeakerAssignation",
    request.withSpeakerAssignation.toString(),
  );
  formData.append("DissertationMeetingId", request.dissertationMeetingId);

  const response = await axiosInstance.post<string>(
    "/transcript-jobs",
    formData,
  );

  return response.data;
};
