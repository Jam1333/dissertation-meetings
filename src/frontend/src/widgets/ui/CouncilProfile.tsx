import {
  Council,
  CouncilCard,
  CouncilMembersTableLink,
  CouncilSpecialitiesTableLink,
  CouncilsTableLink,
} from "@/entities";
import {
  DeleteCouncilButton,
  DownloadCouncilAbsentReportLink,
  DownloadDissertationMeetingCountByMonthReportLink,
  ToggleCouncilIrrelevantButton,
  UpdateCouncilLink,
} from "@/features";

interface CouncilProfileProps {
  council: Council;
}

export const CouncilProfile = ({ council }: CouncilProfileProps) => {
  return (
    <>
      <CouncilCard council={council}>
        <UpdateCouncilLink id={council.id} />
        <DownloadCouncilAbsentReportLink id={council.id} />
        <DownloadDissertationMeetingCountByMonthReportLink
          councilId={council.id}
        />
        <DeleteCouncilButton id={council.id} />
        <ToggleCouncilIrrelevantButton id={council.id} />
        <CouncilsTableLink />
        <CouncilMembersTableLink councilId={council.id} />
        <CouncilSpecialitiesTableLink councilId={council.id} />
      </CouncilCard>
    </>
  );
};
