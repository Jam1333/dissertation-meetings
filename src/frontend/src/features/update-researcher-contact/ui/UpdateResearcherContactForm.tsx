"use client";

import { Researcher } from "@/entities";
import { useActionState } from "react";
import { updateResearcherContactAction } from "../api/updateResearcherContactAction";
import {
  Button,
  CircularProgress,
  Input,
  Paper,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import { ErrorAlert } from "@/shared";

interface UpdateResearcherContactFormProps {
  researcher: Researcher;
}

export const UpdateResearcherContactForm = ({
  researcher,
}: UpdateResearcherContactFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(
    updateResearcherContactAction,
    null,
  );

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
          Обновить контакты исследователя
        </Typography>
        <Stack
          direction={"column"}
          width={"100%"}
          component="form"
          action={formAction}
          justifyContent={"center"}
          alignItems={"center"}
          spacing={2}
          sx={{ mt: 1 }}
        >
          <Input type="hidden" id="id" name="id" value={researcher.id} />
          <TextField
            margin="normal"
            slotProps={{ htmlInput: { maxLength: 12 } }}
            fullWidth
            id="phone-number"
            label="Номер телефона"
            name="phone-number"
            autoComplete="phone-number"
            defaultValue={researcher.phoneNumber}
          />
          <TextField
            margin="normal"
            slotProps={{ htmlInput: { maxLength: 200 } }}
            fullWidth
            id="address"
            label="Адрес"
            name="address"
            autoComplete="address"
            defaultValue={researcher.address}
          />
          {pending ? (
            <CircularProgress />
          ) : (
            <Button type="submit" fullWidth variant="contained">
              Обновить
            </Button>
          )}
        </Stack>
      </Paper>
      {problemDetails && <ErrorAlert problemDetails={problemDetails} />}
    </Stack>
  );
};
