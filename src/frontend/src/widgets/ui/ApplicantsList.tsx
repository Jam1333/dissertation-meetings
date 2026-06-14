import { Applicant, ApplicantsTable } from "@/entities";
import { CreateApplicantLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface ApplicantsListProps {
  applicants: PagedList<Applicant>;
  researcherId: string;
  searchTerm?: string;
}

export const ApplicantsList = ({
  applicants,
  searchTerm,
  researcherId,
}: ApplicantsListProps) => {
  return (
    <>
      <SearchBar title="Соискатели">
        <CreateApplicantLink researcherId={researcherId} />
      </SearchBar>
      <ApplicantsTable applicants={applicants} searchTerm={searchTerm} />
    </>
  );
};
