"use client";

import {
  Checkbox,
  Paper,
  Stack,
  Typography,
  Card,
  CardContent,
  CardHeader,
  Chip,
  Box,
  Avatar,
  Divider,
  useTheme,
  alpha,
  Tooltip,
} from "@mui/material";
import { Expert } from "../model/types";
import { ReactNode } from "react";
import { utcStringToLocalDateTime } from "@/shared";
import {
  AccessTime as AccessTimeIcon,
  Block as BlockIcon,
  Functions as FunctionsIcon,
  CheckCircle as ActiveIcon,
  Person,
  Book,
  Phone,
  HomeFilled,
  Person4,
} from "@mui/icons-material";

interface ExpertCardProps {
  expert: Expert;
  children?: ReactNode;
}

export const ExpertCard = ({ expert, children }: ExpertCardProps) => {
  const theme = useTheme();
  const createdDate = utcStringToLocalDateTime(expert.createdOnUtc);
  const isIrrelevant = expert.irrelevant;

  return (
    <Card
      elevation={3}
      sx={{
        width: "100%",
        borderRadius: 3,
        overflow: "hidden",
        position: "relative",
        borderLeft: 5,
        borderLeftColor: isIrrelevant
          ? theme.palette.error.main
          : theme.palette.primary.main,
        background: `linear-gradient(135deg, 
          ${alpha(theme.palette.background.paper, 0.95)} 0%, 
          ${alpha(theme.palette.background.default, 0.7)} 100%)`,
      }}
    >
      {/* Header Section */}
      <CardHeader
        avatar={
          <Avatar
            sx={{
              bgcolor: theme.palette.primary.main,
              width: 56,
              height: 56,
              boxShadow: 2,
            }}
          >
            <Person4 fontSize="large" />
          </Avatar>
        }
        title={
          <Typography variant="h5" fontWeight="bold" color="primary">
            Эксперт
          </Typography>
        }
        subheader={
          <Stack direction="row" spacing={1} sx={{ mt: 1 }}>
            <Chip
              icon={isIrrelevant ? <BlockIcon /> : <ActiveIcon />}
              label={isIrrelevant ? "Неактуально" : "Актуально"}
              size="small"
              color={isIrrelevant ? "error" : "success"}
              variant="outlined"
              sx={{ fontWeight: "bold" }}
            />
          </Stack>
        }
        sx={{
          pb: 2,
          background: `linear-gradient(90deg, 
            ${alpha(theme.palette.primary.light, 0.1)} 0%, 
            ${alpha(theme.palette.primary.main, 0.05)} 100%)`,
        }}
      />

      <Divider />

      {/* Content Section */}
      <CardContent>
        <Stack spacing={2}>
          {/* Details Section */}
          <Box
            sx={{
              p: 2,
              borderRadius: 2,
              bgcolor: alpha(theme.palette.background.paper, 0.5),
              border: `1px solid ${alpha(theme.palette.divider, 0.1)}`,
              boxShadow: "0 2px 8px rgba(0,0,0,0.05)",
            }}
          >
            <Stack spacing={2.5}>
              {/* FullName Row */}
              <Box sx={{ display: "flex", alignItems: "center", gap: 3 }}>
                <Avatar
                  sx={{
                    bgcolor: alpha(theme.palette.info.main, 0.1),
                    color: theme.palette.info.main,
                    width: 40,
                    height: 40,
                    flexShrink: 0,
                  }}
                >
                  <Person />
                </Avatar>
                <Box sx={{ flex: 1 }}>
                  <Typography
                    variant="caption"
                    color="text.secondary"
                    fontWeight="medium"
                  >
                    ФИО
                  </Typography>
                  <Typography variant="body1" fontWeight="bold">
                    {expert.fullName}
                  </Typography>
                </Box>
              </Box>

              <Divider variant="middle" sx={{ borderStyle: "dashed" }} />

              {/* Degree Row */}
              <Box sx={{ display: "flex", alignItems: "center", gap: 3 }}>
                <Avatar
                  sx={{
                    bgcolor: alpha(theme.palette.success.main, 0.1),
                    color: theme.palette.success.main,
                    width: 40,
                    height: 40,
                    flexShrink: 0,
                  }}
                >
                  <Book />
                </Avatar>
                <Box sx={{ flex: 1 }}>
                  <Typography
                    variant="caption"
                    color="text.secondary"
                    fontWeight="medium"
                  >
                    Степень
                  </Typography>
                  <Typography
                    fontWeight="medium"
                    sx={{
                      fontSize: "1.1rem",
                      lineHeight: 1.4,
                    }}
                  >
                    {expert.degree ?? "Не указано"}
                  </Typography>
                </Box>
              </Box>

              <Divider variant="middle" sx={{ borderStyle: "dashed" }} />

              {/* PhoneNumber Row */}
              <Box sx={{ display: "flex", alignItems: "center", gap: 3 }}>
                <Avatar
                  sx={{
                    bgcolor: alpha(theme.palette.success.main, 0.1),
                    color: theme.palette.success.main,
                    width: 40,
                    height: 40,
                    flexShrink: 0,
                  }}
                >
                  <Phone />
                </Avatar>
                <Box sx={{ flex: 1 }}>
                  <Typography
                    variant="caption"
                    color="text.secondary"
                    fontWeight="medium"
                  >
                    Номер телефона
                  </Typography>
                  <Typography
                    fontWeight="medium"
                    sx={{
                      fontSize: "1.1rem",
                      lineHeight: 1.4,
                    }}
                  >
                    {expert.phoneNumber ?? "Не указано"}
                  </Typography>
                </Box>
              </Box>

              <Divider variant="middle" sx={{ borderStyle: "dashed" }} />

              {/* PhoneNumber Row */}
              <Box sx={{ display: "flex", alignItems: "center", gap: 3 }}>
                <Avatar
                  sx={{
                    bgcolor: alpha(theme.palette.success.main, 0.1),
                    color: theme.palette.success.main,
                    width: 40,
                    height: 40,
                    flexShrink: 0,
                  }}
                >
                  <HomeFilled />
                </Avatar>
                <Box sx={{ flex: 1 }}>
                  <Typography
                    variant="caption"
                    color="text.secondary"
                    fontWeight="medium"
                  >
                    Адрес
                  </Typography>
                  <Typography
                    fontWeight="medium"
                    sx={{
                      fontSize: "1.1rem",
                      lineHeight: 1.4,
                    }}
                  >
                    {expert.address ?? "Не указано"}
                  </Typography>
                </Box>
              </Box>

              <Divider variant="middle" sx={{ borderStyle: "dashed" }} />

              {/* CreatedOnUtc Row */}
              <Box sx={{ display: "flex", alignItems: "center", gap: 3 }}>
                <Avatar
                  sx={{
                    bgcolor: alpha(theme.palette.success.main, 0.1),
                    color: theme.palette.warning.main,
                    width: 40,
                    height: 40,
                    flexShrink: 0,
                  }}
                >
                  <AccessTimeIcon />
                </Avatar>
                <Box sx={{ flex: 1 }}>
                  <Typography
                    variant="caption"
                    color="text.secondary"
                    fontWeight="medium"
                  >
                    Дата создания
                  </Typography>
                  <Typography
                    fontWeight="medium"
                    sx={{
                      fontSize: "1.1rem",
                      lineHeight: 1.4,
                    }}
                  >
                    {createdDate}
                  </Typography>
                </Box>
              </Box>
            </Stack>
          </Box>

          {/* Irrelevant Status Card */}
          <Paper
            elevation={0}
            sx={{
              p: 2,
              borderRadius: 2,
              bgcolor: isIrrelevant
                ? alpha(theme.palette.error.light, 0.08)
                : alpha(theme.palette.success.light, 0.08),
              border: `2px solid ${
                isIrrelevant
                  ? alpha(theme.palette.error.main, 0.2)
                  : alpha(theme.palette.success.main, 0.2)
              }`,
              display: "flex",
              alignItems: "center",
              justifyContent: "space-between",
              transition: "all 0.3s ease",
              "&:hover": {
                borderColor: isIrrelevant
                  ? alpha(theme.palette.error.main, 0.4)
                  : alpha(theme.palette.success.main, 0.4),
              },
            }}
          >
            <Box sx={{ display: "flex", alignItems: "center", gap: 3 }}>
              <Avatar
                sx={{
                  bgcolor: isIrrelevant
                    ? alpha(theme.palette.error.main, 0.1)
                    : alpha(theme.palette.success.main, 0.1),
                  color: isIrrelevant
                    ? theme.palette.error.main
                    : theme.palette.success.main,
                  width: 40,
                  height: 40,
                }}
              >
                <BlockIcon />
              </Avatar>
              <Box>
                <Typography variant="body1">Статус актуальности</Typography>
              </Box>
            </Box>

            <Tooltip title={isIrrelevant ? "Неактуально" : "Актуально"}>
              <Checkbox
                checked={isIrrelevant}
                disabled
                sx={{
                  "&.Mui-checked": {
                    color: theme.palette.error.main,
                  },
                  "&.Mui-disabled": {
                    color: isIrrelevant
                      ? theme.palette.error.main
                      : theme.palette.success.main,
                  },
                  "& .MuiSvgIcon-root": {
                    fontSize: "1.6rem",
                  },
                }}
              />
            </Tooltip>
          </Paper>

          {/* Children Section */}
          {children && (
            <>
              <Divider sx={{ my: 2 }}>
                <Chip
                  icon={<FunctionsIcon />}
                  label="Функции"
                  sx={{
                    fontWeight: "bold",
                    px: 2,
                    py: 1,
                    backgroundColor: alpha(theme.palette.primary.main, 0.1),
                    "& .MuiChip-icon": {
                      fontSize: "1.2rem",
                    },
                  }}
                />
              </Divider>

              <Box
                sx={{
                  p: 3,
                  borderRadius: 3,
                  bgcolor: alpha(theme.palette.background.default, 0.3),
                  border: `2px dashed ${alpha(theme.palette.primary.main, 0.2)}`,
                  transition: "all 0.3s ease",
                  "&:hover": {
                    borderColor: alpha(theme.palette.primary.main, 0.4),
                    bgcolor: alpha(theme.palette.primary.light, 0.05),
                  },
                }}
              >
                <Stack spacing={2}>
                  <Stack
                    direction="row"
                    gap={2}
                    justifyContent="center"
                    alignItems="center"
                    flexWrap="wrap"
                    useFlexGap
                  >
                    {children}
                  </Stack>
                </Stack>
              </Box>
            </>
          )}
        </Stack>
      </CardContent>

      {/* Decorative Corner */}
      <Box
        sx={{
          position: "absolute",
          top: 0,
          right: 0,
          width: 0,
          height: 0,
          borderStyle: "solid",
          borderWidth: "0 56px 56px 0",
          borderColor: `transparent ${
            isIrrelevant
              ? alpha(theme.palette.error.main, 0.1)
              : alpha(theme.palette.primary.main, 0.1)
          } transparent transparent`,
        }}
      />
    </Card>
  );
};
