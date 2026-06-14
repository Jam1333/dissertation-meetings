"use client";

import { Input, InputLabel, MenuItem, Select } from "@mui/material";
import { updateMeetingMemberAction } from "../api/updateMeetingMemberAction";
import { BaseForm } from "@/shared";
import { MeetingMember } from "@/entities";

interface UpdateMeetingMemberFormProps {
  meetingMember: MeetingMember;
}

export const UpdateMeetingMemberForm = ({
  meetingMember,
}: UpdateMeetingMemberFormProps) => {
  return (
    <>
      <BaseForm
        title="Изменить участника заседания"
        submitText="Изменить"
        action={updateMeetingMemberAction}
      >
        <Input id="id" name="id" defaultValue={meetingMember.id} hidden />
        <InputLabel id="participation-status">Статус участия</InputLabel>
        <Select
          required
          fullWidth
          id="participation-status"
          name="participation-status"
          autoComplete="participation-status"
          defaultValue={meetingMember.participationStatus}
        >
          <MenuItem value={"Inactive"}>Молчал</MenuItem>
          <MenuItem value={"Participated"}>Участвовал</MenuItem>
          <MenuItem value={"Unknown"}>Неизвестно</MenuItem>
        </Select>
        <InputLabel id="presence-status">Статус присутствия</InputLabel>
        <Select
          required
          fullWidth
          id="presence-status"
          name="presence-status"
          autoComplete="presence-status"
          defaultValue={meetingMember.presenceInPerson}
        >
          <MenuItem value={"InPerson"}>В живую</MenuItem>
          <MenuItem value={"Remotely"}>Удаленно</MenuItem>
          <MenuItem value={"InAbsentia"}>Отсутсвовал</MenuItem>
        </Select>
      </BaseForm>
    </>
  );
};
