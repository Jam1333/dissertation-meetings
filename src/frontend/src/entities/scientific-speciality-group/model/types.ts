import { ScientificSpeciality } from "@/entities/scientific-speciality/model/types";
import { Entity } from "@/shared";

export interface ScientificSpecialityGroup extends Entity {
    cipher: string;
    name: string;
    scienceFieldId: string;
    scientificSpecialities: ScientificSpeciality[];
}