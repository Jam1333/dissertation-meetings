"use client";

import { Button, CircularProgress } from "@mui/material";
import { ProblemDetails } from "../model/error";
import { useTransition } from "react";
import { handleFileDownload } from "../lib/files/handleFileDownload";

interface ActionButtonProps {
  title?: string;
  fileName: string;
  action: () => Promise<ProblemDetails | Blob>;
}

export const DownloadFileButton = ({
  title = "Скачать файл",
  fileName,
  action,
}: ActionButtonProps) => {
  const [penging, startTransition] = useTransition();

  const handleClick = () => {
    startTransition(async () => {
      const result = await action();

      console.log(result)

      if (result instanceof Blob) {
        handleFileDownload(result, fileName);
      } else {
        alert(result.messages?.at(0) ?? result.title);
      }
    });
  };

  if (penging) {
    return <CircularProgress />;
  }

  return (
    <Button variant="contained" color="warning" onClick={handleClick}>
      {title}
    </Button>
  );
};
