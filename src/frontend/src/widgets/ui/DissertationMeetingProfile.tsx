import {
  ApplicantLink,
  CouncilLink,
  CouncilSpecialityLink,
  DissertationMeeting,
  DissertationMeetingCard,
  DissertationMeetingDocumentsLink,
  MeetingMembersLink,
  TranscriptJobsTableLink,
} from "@/entities";
import {
  CreateDissertationMeetingResultLink,
  DeleteDissertationMeetingButton,
  DeleteDissertationMeetingResult,
  ToggleDissertationMeetingIrrelevantButton,
  UpdateDissertationMeetingLink,
  UpdateDissertationMeetingResultLink,
} from "@/features";

interface DissertationMeetingProfileProps {
  dissertationMeeting: DissertationMeeting;
}

export const DissertationMeetingProfile = ({
  dissertationMeeting,
}: DissertationMeetingProfileProps) => {
  return (
    <DissertationMeetingCard dissertationMeeting={dissertationMeeting}>
      <UpdateDissertationMeetingLink id={dissertationMeeting.id} />
      {!dissertationMeeting.dissertationMeetingResult ? (
        <CreateDissertationMeetingResultLink
          dissertationMeetingId={dissertationMeeting.id}
        />
      ) : (
        <UpdateDissertationMeetingResultLink
          id={dissertationMeeting.dissertationMeetingResult.id}
        />
      )}
      <ToggleDissertationMeetingIrrelevantButton
        dissertationMeeting={dissertationMeeting}
      />
      <DeleteDissertationMeetingButton
        dissertationMeeting={dissertationMeeting}
      />
      {dissertationMeeting.dissertationMeetingResult && (
        <DeleteDissertationMeetingResult
          dissertationMeetingResult={
            dissertationMeeting.dissertationMeetingResult
          }
        />
      )}
      <ApplicantLink id={dissertationMeeting.applicantId} />
      <CouncilSpecialityLink id={dissertationMeeting.councilSpecialityId} />
      <CouncilLink id={dissertationMeeting.councilSpeciality.councilId} />
      <DissertationMeetingDocumentsLink
        dissertationMeetingId={dissertationMeeting.id}
      />
      <MeetingMembersLink dissertationMeetingId={dissertationMeeting.id} />
      <TranscriptJobsTableLink dissertationMeetingId={dissertationMeeting.id} />
    </DissertationMeetingCard>
  );
};
