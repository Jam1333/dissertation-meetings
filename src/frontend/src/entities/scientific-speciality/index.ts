export type { ScientificSpeciality } from "./model/types";

export type { CreateScientificSpecialtiyRequest } from "./api/createScientificSpeciality";
export { createScientificSpeciality } from "./api/createScientificSpeciality";
export { deleteScientificSpeciality } from "./api/deleteScientificSpeciality";
export type { GetAllScientificSpecialitiesRequest } from "./api/getAllScientificSpecialities";
export { getAllScientificSpecialities } from "./api/getAllScientificSpecialities";
export { getScientificSpecialityById } from "./api/getScientificSpecialityById";
export { toggleScientificSpecialityIrrelevant } from "./api/toggleScientificSpecialityIrrelevant";
export type { UpdateScientificSpecialityRequest } from "./api/updateScientificSpeciality";
export { updateScientificSpeciality } from "./api/updateScientificSpeciality";

export { ScientificSpecialitiesTable } from "./ui/ScientificSpecialitiesTable";
export { ScientificSpecialityCard } from "./ui/ScientificSpecialityCard";
export { ScientificSpecialityLink } from "./ui/ScientificSpecialityLink";
