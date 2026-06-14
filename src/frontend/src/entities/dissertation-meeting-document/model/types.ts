import { Entity } from "@/shared";

export interface DissertationMeetingDocument extends Entity {
    documentName: string,
    fileName: string,
    dissertationMeetingId: string,
}