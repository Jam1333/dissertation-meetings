import { Council } from "@/entities/council/model/types";
import { SpecialityScienceBranch } from "@/entities/speciality-science-branch";
import { Entity } from "@/shared";

export interface CouncilSpeciality extends Entity {
    specialityScienceBranchId: string;
    specialityScienceBranch: SpecialityScienceBranch;
    councilId: string;
    council: Council;
}