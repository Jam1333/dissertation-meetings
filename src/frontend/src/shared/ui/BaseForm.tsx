"use client";

import {
  Button,
  CircularProgress,
  Paper,
  Stack,
  Typography,
} from "@mui/material";
import { ReactNode, useActionState } from "react";
import { ErrorAlert, ProblemDetails } from "@/shared";

interface BaseFormProps {
  title: string;
  submitText?: string;
  action: (
    prevState: ProblemDetails | null,
    formData: FormData,
  ) => Promise<ProblemDetails | null>;
  width?: string;
  disabled?: boolean;
  children?: ReactNode;
}

export const BaseForm = ({
  title,
  submitText,
  action,
  width = "35vw",
  disabled,
  children,
}: BaseFormProps) => {
  const [problemDetails, formAction, pending] = useActionState(action, null);

  return (
    <Stack
      width={width}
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
          {title}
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
          {children}
          {submitText && (
            <>
              {pending ? (
                <CircularProgress />
              ) : (
                <Button
                  type="submit"
                  fullWidth
                  variant="contained"
                  disabled={disabled}
                >
                  {submitText}
                </Button>
              )}
            </>
          )}
        </Stack>
      </Paper>
      {problemDetails && <ErrorAlert problemDetails={problemDetails} />}
    </Stack>
  );
};
