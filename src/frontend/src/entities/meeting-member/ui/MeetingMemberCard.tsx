"use client";

import {
  MeetingMember,
  participationStatusRU,
  presenceStatusRU,
} from "../model/types";
import { ReactNode } from "react";
import { BaseCard, CardRow } from "@/shared";
import {
  NoMeetingRoom,
  GroupSharp,
  GroupAddTwoTone,
  Portrait,
  CropPortrait,
} from "@mui/icons-material";

interface MeetingMemberCardProps {
  meetingMember: MeetingMember;
  children?: ReactNode;
}

export const MeetingMemberCard = ({
  meetingMember,
  children,
}: MeetingMemberCardProps) => {
  return (
    <>
      <BaseCard
        avatar={<NoMeetingRoom fontSize="large" />}
        title="Участник заседания"
        features={children}
        entity={meetingMember}
      >
        {/* Council Member Row */}
        <CardRow
          title="Участник диссертационного совета"
          value={`${meetingMember.councilMember.expert.fullName} (${meetingMember.councilMember.councilMemberRole.name})`}
          avatar={<GroupSharp />}
        />
        {/* Meeting Member Role Row */}
        <CardRow
          title="Роль участника заседания"
          value={meetingMember.meetingMemberRole.name}
          avatar={<GroupAddTwoTone />}
        />
        {/* Presence Statuc Row */}
        <CardRow
          title="Статус присутствия"
          value={presenceStatusRU[meetingMember.presenceInPerson]}
          avatar={<Portrait />}
        />
        {/* Participation Status Row */}
        <CardRow
          title="Статус участия"
          value={participationStatusRU[meetingMember.participationStatus]}
          avatar={<CropPortrait />}
        />
      </BaseCard>
    </>
  );
};
