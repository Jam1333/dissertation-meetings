import { Applicant, ApplicantCard, ResearcherLink } from "@/entities";
import {
  DeleteApplicantButton,
  ToggleApplicantIrrelevantButton,
  UpdateApplicantLink,
} from "@/features";

interface ApplicantProfileProps {
  applicant: Applicant;
}

export const ApplicantProfile = ({ applicant }: ApplicantProfileProps) => {
  return (
    <ApplicantCard applicant={applicant}>
      <UpdateApplicantLink id={applicant.id} />
      <ToggleApplicantIrrelevantButton applicant={applicant} />
      <DeleteApplicantButton applicant={applicant} />
      <ResearcherLink id={applicant.researcherId} />
    </ApplicantCard>
  );
};
