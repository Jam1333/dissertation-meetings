"use client";

import {
  Checkbox,
  Stack,
  Typography,
  Card,
  CardContent,
  CardHeader,
  Divider,
  Chip,
  Box,
  Avatar,
  useTheme,
  alpha,
} from "@mui/material";
import { ScienceField } from "../model/types";
import { ReactNode } from "react";
import {
  Science as ScienceIcon,
  Code as CodeIcon,
  Title as TitleIcon,
  Block as BlockIcon,
  Functions as FunctionsIcon,
  AccessTime as AccessTimeIcon,
  CheckCircle,
} from "@mui/icons-material";
import { utcStringToLocalDateTime } from "@/shared";

interface ScienceFieldCardProps {
  scienceField: ScienceField;
  children?: ReactNode;
}

export const ScienceFieldCard = ({
  scienceField,
  children,
}: ScienceFieldCardProps) => {
  const theme = useTheme();

  return (
    <Card
      elevation={3}
      sx={{
        width: "100%",
        borderRadius: 3,
        overflow: "hidden",
        borderLeft: 5,
        borderLeftColor: scienceField.irrelevant
          ? theme.palette.error.light
          : theme.palette.primary.main,
        background: `linear-gradient(135deg, ${alpha(
          theme.palette.background.paper,
          0.95,
        )} 0%, ${alpha(theme.palette.background.default, 0.7)} 100%)`,
      }}
    >
      <CardHeader
        avatar={
          <Avatar
            sx={{
              bgcolor: theme.palette.primary.main,
              width: 56,
              height: 56,
            }}
          >
            <ScienceIcon fontSize="large" />
          </Avatar>
        }
        title={
          <Typography variant="h5" fontWeight="bold" color="primary">
            Область науки
          </Typography>
        }
        subheader={
          <Stack direction="row" spacing={1} sx={{ mt: 1 }}>
            <Chip
              icon={scienceField.irrelevant ? <BlockIcon /> : <CheckCircle />}
              label={scienceField.irrelevant ? "Неактуально" : "Актуально"}
              size="small"
              color={scienceField.irrelevant ? "error" : "success"}
              variant="outlined"
              sx={{ fontWeight: "bold" }}
            />
          </Stack>
        }
        sx={{
          pb: 1,
          background: `linear-gradient(90deg, ${alpha(
            theme.palette.primary.light,
            0.1,
          )} 0%, ${alpha(theme.palette.primary.main, 0.05)} 100%)`,
        }}
      />

      <Divider />

      <CardContent>
        <Stack spacing={3}>
          <Box
            sx={{
              p: 2,
              borderRadius: 2,
              bgcolor: alpha(theme.palette.background.paper, 0.5),
              border: `1px solid ${alpha(theme.palette.divider, 0.1)}`,
            }}
          >
            <Stack spacing={2.5}>
              <Box sx={{ display: "flex", alignItems: "center", gap: 2 }}>
                <Avatar
                  sx={{
                    bgcolor: alpha(theme.palette.info.main, 0.1),
                    color: theme.palette.info.main,
                    width: 40,
                    height: 40,
                  }}
                >
                  <CodeIcon />
                </Avatar>
                <Box>
                  <Typography
                    variant="caption"
                    color="text.secondary"
                    fontWeight="medium"
                  >
                    Шифр
                  </Typography>
                  <Typography variant="body1" fontWeight="bold">
                    {scienceField.cipher}
                  </Typography>
                </Box>
              </Box>

              <Divider variant="middle" />

              <Box sx={{ display: "flex", alignItems: "center", gap: 2 }}>
                <Avatar
                  sx={{
                    bgcolor: alpha(theme.palette.success.main, 0.1),
                    color: theme.palette.success.main,
                    width: 40,
                    height: 40,
                  }}
                >
                  <TitleIcon />
                </Avatar>
                <Box>
                  <Typography
                    variant="caption"
                    color="text.secondary"
                    fontWeight="medium"
                  >
                    Название
                  </Typography>
                  <Typography variant="body1" fontWeight="medium">
                    {scienceField.name}
                  </Typography>
                </Box>
              </Box>

              <Divider variant="middle" />

              <Box sx={{ display: "flex", alignItems: "center", gap: 2 }}>
                <Avatar
                  sx={{
                    bgcolor: alpha(theme.palette.success.main, 0.1),
                    color: theme.palette.warning.main,
                    width: 40,
                    height: 40,
                  }}
                >
                  <AccessTimeIcon />
                </Avatar>
                <Box>
                  <Typography
                    variant="caption"
                    color="text.secondary"
                    fontWeight="medium"
                  >
                    Дата создания
                  </Typography>
                  <Typography variant="body1" fontWeight="medium">
                    {utcStringToLocalDateTime(scienceField.createdOnUtc)}
                  </Typography>
                </Box>
              </Box>
            </Stack>
          </Box>

          <Box
            sx={{
              p: 2,
              borderRadius: 2,
              bgcolor: scienceField.irrelevant
                ? alpha(theme.palette.error.light, 0.05)
                : alpha(theme.palette.success.light, 0.05),
              border: `1px solid ${
                scienceField.irrelevant
                  ? alpha(theme.palette.error.light, 0.2)
                  : alpha(theme.palette.success.light, 0.2)
              }`,
              display: "flex",
              alignItems: "center",
              justifyContent: "space-between",
            }}
          >
            <Box sx={{ display: "flex", alignItems: "center", gap: 2 }}>
              <Avatar
                sx={{
                  bgcolor: scienceField.irrelevant
                    ? alpha(theme.palette.error.main, 0.1)
                    : alpha(theme.palette.success.main, 0.1),
                  color: scienceField.irrelevant
                    ? theme.palette.error.main
                    : theme.palette.success.main,
                  width: 40,
                  height: 40,
                }}
              >
                <BlockIcon />
              </Avatar>
              <Typography variant="body1" fontWeight="medium">
                Статус актуальности
              </Typography>
            </Box>
            <Checkbox
              checked={scienceField.irrelevant}
              disabled
              sx={{
                "&.Mui-checked": {
                  color: theme.palette.error.main,
                },
                "&.Mui-disabled": {
                  color: scienceField.irrelevant
                    ? theme.palette.error.main
                    : theme.palette.action.disabled,
                },
              }}
            />
          </Box>

          {children && (
            <>
              <Divider>
                <Chip
                  icon={<FunctionsIcon />}
                  label="Функции"
                  variant="outlined"
                  sx={{ fontWeight: "bold" }}
                />
              </Divider>

              <Box
                sx={{
                  p: 2,
                  borderRadius: 2,
                  bgcolor: alpha(theme.palette.primary.light, 0.03),
                  border: `1px dashed ${alpha(
                    theme.palette.primary.main,
                    0.2,
                  )}`,
                }}
              >
                <Stack
                  direction={"row"}
                  gap={2}
                  justifyContent={"center"}
                  alignItems={"center"}
                  flexWrap="wrap"
                >
                  {children}
                </Stack>
              </Box>
            </>
          )}
        </Stack>
      </CardContent>
    </Card>
  );
};
