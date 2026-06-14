"use client";

import {
  Button,
  Checkbox,
  Input,
  InputLabel,
  Link,
  MenuItem,
  Paper,
  Select,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TextField,
} from "@mui/material";
import { createMeetingMemberAction } from "../api/createMeetingMemberAction";
import {
  BaseForm,
  CustomTablePagination,
  PagedList,
  SearchBar,
  useDynamicSearchParams,
  utcStringToLocalDateTime,
} from "@/shared";
import {
  CouncilMember,
  DissertationMeeting,
  MeetingMemberRole,
} from "@/entities";
import Highlighter from "react-highlight-words";

interface CreateMeetingMemberFormProps {
  dissertationMeeting: DissertationMeeting;
  councilMembers?: PagedList<CouncilMember>;
  councilMember?: CouncilMember;
  meetingMemberRoles?: PagedList<MeetingMemberRole>;
  meetingMemberRole?: MeetingMemberRole;
  searchTerm?: string;
}

export const CreateMeetingMemberForm = ({
  dissertationMeeting,
  councilMembers,
  councilMember,
  meetingMemberRoles,
  meetingMemberRole,
  searchTerm,
}: CreateMeetingMemberFormProps) => {
  const { setSearchParam } = useDynamicSearchParams();

  const disabled = !councilMember || !meetingMemberRole;

  return (
    <Stack
      maxWidth={700}
      minWidth={350}
      width={"75vw"}
      direction={"column"}
      spacing={2}
    >
      <BaseForm
        width="100%"
        title="Создать участника заседания"
        submitText="Создать"
        action={createMeetingMemberAction}
        disabled={disabled}
      >
        <Input
          id="dissertation-meeting-id"
          name="dissertation-meeting-id"
          defaultValue={dissertationMeeting.id}
          hidden
        />
        <TextField
          margin="normal"
          required
          fullWidth
          id="dissertation-meeting"
          label="Заседание"
          name="dissertation-meeting"
          autoComplete="dissertation-meeting"
          defaultValue={dissertationMeeting.topic}
          disabled
        />
        <Input
          id="council-member-id"
          name="council-member-id"
          defaultValue={councilMember?.id}
          hidden
        />
        <TextField
          margin="normal"
          required
          fullWidth
          id="council-member"
          label="Член диссертационного совета"
          name="council-member"
          autoComplete="council-member"
          defaultValue={
            councilMember &&
            `${councilMember.expert.fullName} (${councilMember.councilMemberRole.name})`
          }
          disabled
        />
        <Input
          id="meeting-member-role-id"
          name="meeting-member-role-id"
          defaultValue={meetingMemberRole?.id}
          hidden
        />
        <TextField
          margin="normal"
          required
          fullWidth
          id="meeting-member-roler"
          label="Роль участника заседания"
          name="meeting-member-role"
          autoComplete="meeting-member-role"
          defaultValue={meetingMemberRole?.name}
          disabled
        />
        <InputLabel id="participation-status">Статус участия</InputLabel>
        <Select
          required
          fullWidth
          id="participation-status"
          name="participation-status"
          autoComplete="participation-status"
          defaultValue={"Unknown"}
          disabled={disabled}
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
          defaultValue={"InAbsentia"}
          disabled={disabled}
        >
          <MenuItem value={"InPerson"}>В живую</MenuItem>
          <MenuItem value={"Remotely"}>Удаленно</MenuItem>
          <MenuItem value={"InAbsentia"}>Отсутсвовал</MenuItem>
        </Select>
      </BaseForm>
      {!councilMember && councilMembers && (
        <>
          <SearchBar title="Члены диссертационного совета" excludeSearchBar />
          <Paper>
            <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
              <Table aria-label="simple table">
                <TableHead>
                  <TableRow>
                    <TableCell>Эксперт</TableCell>
                    <TableCell>Роль</TableCell>
                    <TableCell>Дата создания</TableCell>
                    <TableCell>Неактуально</TableCell>
                    <TableCell>Действие</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {councilMembers.items.map((councilMember) => {
                    return (
                      <TableRow
                        key={councilMember.id}
                        sx={{
                          "&:last-child td, &:last-child th": { border: 0 },
                        }}
                      >
                        <TableCell>
                          <Link
                            href={`/council-members/${councilMember.id}`}
                            style={{ textDecorationLine: "underline" }}
                          >
                            {councilMember.expert.fullName}
                          </Link>
                        </TableCell>
                        <TableCell>
                          {councilMember.councilMemberRole.name}
                        </TableCell>
                        <TableCell>
                          {utcStringToLocalDateTime(councilMember.createdOnUtc)}
                        </TableCell>
                        <TableCell>
                          <Checkbox
                            checked={councilMember.irrelevant}
                            disabled
                          />
                        </TableCell>
                        <TableCell>
                          <Button
                            onClick={() =>
                              setSearchParam(
                                "councilMemberId",
                                councilMember.id,
                              )
                            }
                          >
                            Выбрать
                          </Button>
                        </TableCell>
                      </TableRow>
                    );
                  })}
                </TableBody>
              </Table>
              <CustomTablePagination pagedList={councilMembers} />
            </TableContainer>
          </Paper>
        </>
      )}
      {councilMember && !meetingMemberRole && meetingMemberRoles && (
        <>
          <SearchBar title="Роли участника заседания" />
          <Paper>
            <TableContainer sx={{ overflowX: "auto" }} component={Paper}>
              <Table aria-label="simple table">
                <TableHead>
                  <TableRow>
                    <TableCell>Название</TableCell>
                    <TableCell>Дата создания</TableCell>
                    <TableCell>Неактуально</TableCell>
                    <TableCell>Действие</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {meetingMemberRoles.items.map((meetingMemberRole) => (
                    <TableRow
                      key={meetingMemberRole.id}
                      sx={{ "&:last-child td, &:last-child th": { border: 0 } }}
                    >
                      <TableCell>
                        <Link
                          href={`/meeting-member-roles/${meetingMemberRole.id}`}
                          style={{ textDecoration: "underline" }}
                        >
                          <Highlighter
                            searchWords={[searchTerm ?? ""]}
                            autoEscape={true}
                            textToHighlight={meetingMemberRole.name}
                          />
                        </Link>
                      </TableCell>
                      <TableCell>
                        {utcStringToLocalDateTime(
                          meetingMemberRole.createdOnUtc,
                        )}
                      </TableCell>
                      <TableCell>
                        <Checkbox
                          checked={meetingMemberRole.irrelevant}
                          disabled
                        />
                      </TableCell>
                      <TableCell>
                        <Button
                          onClick={() =>
                            setSearchParam(
                              "meetingMemberRoleId",
                              meetingMemberRole.id,
                            )
                          }
                        >
                          Выбрать
                        </Button>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
              <CustomTablePagination pagedList={meetingMemberRoles} />
            </TableContainer>
          </Paper>
        </>
      )}
    </Stack>
  );
};
