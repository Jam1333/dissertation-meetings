import { ScienceBranch } from "@/entities/science-branch";
import { ScientificSpeciality } from "@/entities/scientific-speciality";
import { Entity } from "@/shared";

export interface SpecialityScienceBranch extends Entity {
    scientificSpecialityId: string;
    scientificSpeciality: ScientificSpeciality;
    scienceBranchId: string;
    scienceBranch: ScienceBranch;
}