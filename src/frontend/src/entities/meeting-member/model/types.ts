import { CouncilMember } from "@/entities/council-member";
import { MeetingMemberRole } from "@/entities/meeting-member-role";
import { Entity } from "@/shared";

export enum ParticipationStatus {
  Inactive = "Inactive",
  Participated = "Participated",
  Unknown = "Unknown",
}

export enum PresenceStatus {
  InPerson = "InPerson",
  Remotely = "Remotely",
  InAbsentia = "InAbsentia",
}

export const participationStatusRU: Record<ParticipationStatus, string> = {
  Inactive: "Молчал",
  Participated: "Участвовал",
  Unknown: "Неизвестно",
};

export const presenceStatusRU = {
  InPerson: "В живую",
  Remotely: "Удаленно",
  InAbsentia: "Отсутствовал",
};

export interface MeetingMember extends Entity {
  councilMemberId: string;
  councilMember: CouncilMember;
  dissertationMeetingId: string;
  meetingMemberRoleId: string;
  meetingMemberRole: MeetingMemberRole;
  presenceInPerson: PresenceStatus;
  participationStatus: ParticipationStatus;
}
