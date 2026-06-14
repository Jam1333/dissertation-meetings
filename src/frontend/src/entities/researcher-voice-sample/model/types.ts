import { Entity } from "@/shared";

export interface ResearcherVoiceSample extends Entity {
    fileName: string;
    fileContent: string;
    researcherId: string;
}