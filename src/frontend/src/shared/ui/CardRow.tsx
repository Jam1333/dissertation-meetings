"use client";

import {
  alpha,
  Avatar,
  Box,
  Divider,
  Typography,
  useTheme,
} from "@mui/material";
import { ReactNode } from "react";

interface CardRowProps {
  title: string;
  value: ReactNode;
  avatar: ReactNode;
  isIndex?: boolean;
}

export const CardRow = ({ title, value, avatar, isIndex }: CardRowProps) => {
  const theme = useTheme();

  const palletteColor = isIndex ? theme.palette.info.main : theme.palette.success.main;

  return (
    <>
      <Box sx={{ display: "flex", alignItems: "center", gap: 3 }}>
        <Avatar
          sx={{
            bgcolor: alpha(palletteColor, 0.1),
            color: palletteColor,
            width: 40,
            height: 40,
            flexShrink: 0,
          }}
        >
          {avatar}
        </Avatar>
        <Box sx={{ flex: 1 }}>
          <Typography
            variant="caption"
            color="text.secondary"
            fontWeight="medium"
          >
            {title}
          </Typography>
          <Typography
            fontWeight="medium"
            sx={{
              fontSize: "1.1rem",
              lineHeight: 1.4,
            }}
          >
            {value}
          </Typography>
        </Box>
      </Box>
      <Divider variant="middle" sx={{ borderStyle: "dashed" }} />
    </>
  );
};
