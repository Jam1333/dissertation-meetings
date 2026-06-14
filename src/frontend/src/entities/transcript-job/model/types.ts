import { Entity } from "@/shared";

export enum JobStatus {
  InProcess = "InProcess",
  Completed = "Completed",
  Error = "Error",
}

export const jobStatusRU: Record<JobStatus, string> = {
  InProcess: "В процессе",
  Completed: "Готово",
  Error: "Ошибка",
};

export interface TranscriptJob extends Entity {
  audioFileName: string;
  transcriptFileName?: string;
  transcriptDebugFileName?: string;
  withTextUpgrade: boolean;
  withSpeakerAssignation: boolean;
  status: JobStatus;
  errorMessage?: string;
  dissertationMeetingId: string;
}
