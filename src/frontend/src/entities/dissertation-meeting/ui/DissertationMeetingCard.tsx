import { ReactNode } from "react";
import { DissertationMeeting } from "../model/types";
import { BaseCard, CardRow, utcStringToLocalDateTime } from "@/shared";
import {
  AccessTime,
  BookmarkAdded,
  GroupAdd,
  GroupOff,
  MeetingRoom,
  PlaceOutlined,
  ResetTvOutlined,
  TypeSpecimen,
  WorkHistory,
} from "@mui/icons-material";

interface DissertationMeetingCard {
  dissertationMeeting: DissertationMeeting;
  children?: ReactNode;
}

export const DissertationMeetingCard = ({
  dissertationMeeting,
  children,
}: DissertationMeetingCard) => {
  return (
    <>
      <BaseCard
        avatar={<MeetingRoom fontSize="large" />}
        title="Заседание"
        features={children}
        entity={dissertationMeeting}
      >
        {/* Topic Row */}
        <CardRow
          title="Тема"
          value={dissertationMeeting.topic}
          avatar={<BookmarkAdded />}
          isIndex
        />
        {/* Type Row */}
        <CardRow
          title="Тип диссертации"
          value={dissertationMeeting.dissertationType}
          avatar={<TypeSpecimen />}
        />
        {/* Applicant Row */}
        <CardRow
          title="Соискатель"
          value={`${dissertationMeeting.applicant.researcher.fullName} (${dissertationMeeting.applicant.degree})`}
          avatar={<WorkHistory />}
        />
        {/* Council Row */}
        <CardRow
          title="Диссертационный совет"
          value={dissertationMeeting.councilSpeciality.council.cipher}
          avatar={<GroupOff />}
        />
        {/* Council Speciality Row */}
        <CardRow
          title="Направление диссертационного совета"
          value={`${dissertationMeeting.councilSpeciality.specialityScienceBranch.scientificSpeciality.cipher} ${dissertationMeeting.councilSpeciality.specialityScienceBranch.scientificSpeciality.name} (${dissertationMeeting.councilSpeciality.specialityScienceBranch.scienceBranch.name})`}
          avatar={<GroupAdd />}
        />
        <CardRow
          title="Результат"
          value={
            dissertationMeeting.dissertationMeetingResult
              ? `
              Голосов за: ${dissertationMeeting?.dissertationMeetingResult?.positiveVotes} | 
              Голосов против: ${dissertationMeeting?.dissertationMeetingResult?.negativeVotes}
            `
              : "Нет"
          }
          avatar={<ResetTvOutlined />}
        />
        {/* Defence Place Row */}
        <CardRow
          title="Место защиты"
          value={dissertationMeeting.defencePlace}
          avatar={<PlaceOutlined />}
        />
        {/* Defence Date Row */}
        <CardRow
          title="Дата защиты"
          value={utcStringToLocalDateTime(dissertationMeeting.defenceDateTime)}
          avatar={<AccessTime />}
        />
      </BaseCard>
    </>
  );
};
