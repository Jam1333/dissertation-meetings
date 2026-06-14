export type { Researcher } from "./model/types";

export type { CreateResearcherRequest } from "./api/createResearcher";
export { createResearcher } from "./api/createResearcher";
export { deleteResearcher } from "./api/deleteResearcher";
export type { GetAllResearchersRequest } from "./api/getAllResearchers";
export { getAllResearchers } from "./api/getAllResearchers";
export { getResearcherById } from "./api/getResearcherById";
export { toggleResearcherIrrelevant } from "./api/toggleResearcherIrrelevant";
export type { UpdateResearcherContactRequest } from "./api/updateResearcherContact";
export { updateResearcherContact } from "./api/updateResearcherContact";
export type { UpdateResearcherInformationRequest } from "./api/updateResearcherInformation";
export { updateResearcherInformation } from "./api/updateResearcherInformation";

export { ResearhcerCard } from "./ui/ResearcherCard";
export { ResearchersTable } from "./ui/ResearchersTable";
export { ResearchersTableLink } from "./ui/ResearchersTableLink";
export { ResearcherLink } from "./ui/ResearcherLink";
