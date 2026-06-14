import { Entity } from "@/shared";

export interface DissertationMeetingResult extends Entity {
  positiveVotes: number;
  negativeVotes: number;
  dissertationMeetingId: string;
}
