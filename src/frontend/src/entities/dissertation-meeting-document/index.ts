export type { DissertationMeetingDocument } from "./model/types";

export type { CreateDissertationMeetingDocumentRequest } from "./api/createDissertationMeetingDocument";
export { createDissertationMeetingDocument } from "./api/createDissertationMeetingDocument";
export { deleteDissertationMeetingDocument } from "./api/deleteDissertationMeetingDocument";
export type { GetAllDissertationMeetingDocumentsRequest } from "./api/getAllDissertationMeetingDocuments";
export { getAllDissertationMeetingDocuments } from "./api/getAllDissertationMeetingDocuments";
export { getDissertationMeetingDocumentById } from "./api/getDissertationMeetingDocumentById";
export { getDissertationMeetingDocumentFile } from "./api/getDissertationMeetingDocumentFile";
export { toggleDissertationMeetingDocumentIrrelevant } from "./api/toggleDissertationMeetingDocumentIrrelevant";
export type { UpdateDissertationMeetingDocumentRequest } from "./api/updateDissertationMeetingDocument";
export { updateDissertationMeetingDocument } from "./api/updateDissertationMeetingDocument";

export { DissertationMeetingDocumentsTable } from "./ui/DissertationMeetingDocumentsTable";
export { DissertationMeetingDocumentCard } from "./ui/DissertationMeetingDocumentCard";
export { DissertationMeetingDocumentsLink } from "./ui/DissertationMeetingDocumentsLink";
