import { Entity } from "@/shared";

export interface ApplicantDocument extends Entity {
  documentName: string;
  fileName: string;
  applicantId: string;
}
