import { ApplicantDocument } from "@/entities/applicant-document";
import { Researcher } from "@/entities/researcher";
import { Entity } from "@/shared";

export interface Applicant extends Entity {
  degree: string;
  researcherId: string;
  researcher: Researcher;
  applicantDocuments: ApplicantDocument[];
}
