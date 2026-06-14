import { Applicant } from "@/entities/applicant";
import { CouncilSpeciality } from "@/entities/council-speciality";
import { DissertationMeetingResult } from "@/entities/dissertation-meeting-result";
import { Entity } from "@/shared";

export interface DissertationMeeting extends Entity {
  topic: string;
  dissertationType: string;
  defencePlace: string;
  applicantId: string;
  applicant: Applicant;
  councilSpecialityId: string;
  councilSpeciality: CouncilSpeciality;
  defenceDateTime: string;
  // meetingMembers: MeetingMember[],
  // dissertationMeetingDocuments: DissertationMeetingDocument[],
  dissertationMeetingResult: DissertationMeetingResult,
}
