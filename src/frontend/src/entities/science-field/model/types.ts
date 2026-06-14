import { ScientificSpecialityGroup } from "@/entities/scientific-speciality-group";
import { Entity } from "@/shared";

export interface ScienceField extends Entity {
  cipher: string;
  name: string;
  scientificSpecialitiesGroups: ScientificSpecialityGroup[];
}
