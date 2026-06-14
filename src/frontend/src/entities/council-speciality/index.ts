export type { CouncilSpeciality } from "./model/types";

export type { CreateCouncilSpecialityRequest } from "./api/createCouncilSpeciality";
export { createCouncilSpeciality } from "./api/createCouncilSpeciality";
export { deleteCouncilSpeciality } from "./api/deleteCouncilSpeciality";
export type { GetAllCouncilSpecialitiesRequest } from "./api/getAllCouncilSpecialities";
export { getAllCouncilSpecialities } from "./api/getAllCouncilSpecialities";
export { getCouncilSpecialityById } from "./api/getCouncilSpecialityById";
export { toggleCouncilSpecialityIrrelevant } from "./api/toggleCouncilSpecialityIrrelevant";

export { CouncilSpecialitiesTable } from "./ui/CouncilSpecialitiesTable";
export { CouncilSpecialityCard } from "./ui/CouncilSpecialityCard";
export { CouncilSpecialitiesTableLink } from "./ui/CouncilSpecialitiesTableLink";
export { CouncilSpecialityLink } from "./ui/CouncilSpecialityLink";
