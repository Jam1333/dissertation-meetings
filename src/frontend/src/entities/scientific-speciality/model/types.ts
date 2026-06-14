import { Entity } from "@/shared";

export interface ScientificSpeciality extends Entity {
    cipher: string;
    name: string;
    scientificSpecialitiesGroupId: string;
}