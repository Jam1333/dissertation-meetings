import { Entity } from "@/shared";

export interface ExpertVoiceSample extends Entity {
    fileName: string;
    fileContent: string;
    expertId: string;
}