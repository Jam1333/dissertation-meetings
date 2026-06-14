import { ApplicantDocument, ApplicantDocumentsTable } from "@/entities";
import { CreateApplicantDocumentLink } from "@/features";
import { PagedList, SearchBar } from "@/shared";

interface ApplicantDocumentsListProps {
  applicantDocuments: PagedList<ApplicantDocument>;
  applicantId: string;
  searchTerm?: string;
}

export const ApplicantDocumentsList = ({
  applicantDocuments,
  applicantId,
  searchTerm,
}: ApplicantDocumentsListProps) => {
  return (
    <>
      <SearchBar title="Документы соискателя">
        <CreateApplicantDocumentLink applicantId={applicantId} />
      </SearchBar>
      <ApplicantDocumentsTable
        applicantDocuments={applicantDocuments}
        searchTerm={searchTerm}
      />
    </>
  );
};
