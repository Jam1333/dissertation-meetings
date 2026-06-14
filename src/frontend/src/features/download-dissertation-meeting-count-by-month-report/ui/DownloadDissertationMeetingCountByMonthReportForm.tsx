"use client";

import {
  Checkbox,
  InputLabel,
  Paper,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import { downloadDissertationMeetingCountByMonthReportAction } from "../api/downloadDissertationMeetingCountByMonthReportAction";
import { DownloadFileButton } from "@/shared";
import { Council } from "@/entities";
import { useState } from "react";

interface DownloadDissertationMeetingCountByMonthReportFormProps {
  council: Council;
}

export const DownloadDissertationMeetingCountByMonthReportForm = ({
  council,
}: DownloadDissertationMeetingCountByMonthReportFormProps) => {
  const [startDateTime, setStartDateTime] = useState<string | undefined>();
  const [endDateTime, setEndDateTime] = useState<string | undefined>();
  const [ignoreIrrelevant, setIgnoreIrrelevant] = useState<boolean>(false);

  return (
    <Stack
      width={"30vw"}
      minWidth={325}
      direction={"column"}
      justifyContent={"center"}
      alignItems={"center"}
      spacing={2}
    >
      <Paper
        sx={{
          width: "100%",
          marginTop: 8,
          padding: 4,
          display: "flex",
          flexDirection: "column",
          alignItems: "center",
        }}
      >
        <Typography
          component="h1"
          variant="h5"
          fontWeight={"bold"}
          textAlign={"center"}
        >
          Создать отчет по заседаниям за месяц
        </Typography>
        <Stack
          direction={"column"}
          width={"100%"}
          component="form"
          justifyContent={"center"}
          alignItems={"center"}
          spacing={2}
          sx={{ mt: 1 }}
        >
          <InputLabel>Диссертационный совет</InputLabel>
          <TextField
            margin="normal"
            required
            slotProps={{ htmlInput: { maxLength: 100 } }}
            fullWidth
            id="council"
            name="Диссертационный совет"
            autoComplete="council"
            defaultValue={council.cipher}
            disabled
          />
          <InputLabel>Начальная дата</InputLabel>
          <TextField
            type="datetime-local"
            margin="normal"
            required
            fullWidth
            id="start-date"
            name="start-date"
            autoComplete="start-date"
            onChange={(e) => {
              if (!e.target.value) {
                setStartDateTime(undefined);
              } else {
                setStartDateTime(new Date(e.target.value).toISOString());
              }
            }}
          />
          <InputLabel>Конечная дата</InputLabel>
          <TextField
            type="datetime-local"
            margin="normal"
            required
            fullWidth
            id="end-date"
            name="end-date"
            autoComplete="end-date"
            onChange={(e) => {
              if (!e.target.value) {
                setEndDateTime(undefined);
              } else {
                setEndDateTime(new Date(e.target.value).toISOString());
              }
            }}
          />
          <InputLabel>Игнорировать неактуальные данные</InputLabel>
          <Checkbox
            id="end-date"
            name="end-date"
            onChange={(e) => setIgnoreIrrelevant(Boolean(e.target.value))}
          />
          <DownloadFileButton
            title="Скачать отчет"
            fileName="meeting-count-by-month-report.pdf"
            action={() =>
              downloadDissertationMeetingCountByMonthReportAction({
                councilId: council.id,
                startDateTime,
                endDateTime,
                ignoreIrrelevant,
              })
            }
          />
        </Stack>
      </Paper>
    </Stack>
  );
};
