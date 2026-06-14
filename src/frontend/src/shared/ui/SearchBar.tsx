"use client";

import { Close, Search, FilterList, ClearAll } from "@mui/icons-material";
import {
  Box,
  Checkbox,
  IconButton,
  Paper,
  Stack,
  TextField,
  Typography,
  InputAdornment,
  Chip,
  Button,
  Divider,
  Card,
  CardContent,
  FormControlLabel,
  useTheme,
  alpha,
  Fade,
  Slide,
} from "@mui/material";
import { ChangeEvent, ReactNode, useEffect, useState } from "react";
import { usePathname, useRouter, useSearchParams } from "next/navigation";

interface SearchBarProps {
  title?: string;
  children?: ReactNode;
  excludeSearchBar?: boolean;
}

export const SearchBar = ({
  title,
  children,
  excludeSearchBar,
}: SearchBarProps) => {
  const [searchTerm, setSearchTerm] = useState<string | undefined>();
  const [currentSearchTerm, setCurrentSearchTerm] = useState<
    string | undefined
  >();
  const [ignoreIrrelevant, setIgnoreIrrelevant] = useState(false);

  const router = useRouter();
  const pathname = usePathname();
  const searchParams = useSearchParams();
  const theme = useTheme();

  const onSearchTermChange = (event: ChangeEvent<HTMLTextAreaElement>) => {
    setSearchTerm(event.target.value);
  };

  useEffect(() => {
    setCurrentSearchTerm(searchParams.get("searchTerm") ?? undefined);
    setIgnoreIrrelevant(searchParams.get("ignoreIrrelevant") === "true");
  }, [searchParams]);

  const onSearchClick = () => {
    setCurrentSearchTerm(searchTerm);
    const currentParams = new URLSearchParams(searchParams.toString());

    if (searchTerm) {
      currentParams.set("searchTerm", searchTerm);
    } else {
      currentParams.delete("searchTerm");
    }

    const queryString = currentParams.toString();
    router.push(`${pathname}?${queryString}`);
  };

  const onCloseClick = async () => {
    const currentParams = new URLSearchParams(searchParams.toString());
    currentParams.delete("searchTerm");
    const queryString = currentParams.toString();
    router.push(`${pathname}?${queryString}`);
  };

  const onIgnoreIrrelevantChanged = (
    event: ChangeEvent<HTMLInputElement>,
    checked: boolean,
  ) => {
    const currentParams = new URLSearchParams(searchParams.toString());
    currentParams.set("ignoreIrrelevant", checked.toString());
    const queryString = currentParams.toString();
    router.push(`${pathname}?${queryString}`);
  };

  const handleClearAll = () => {
    setSearchTerm("");
    const currentParams = new URLSearchParams(searchParams.toString());
    currentParams.delete("searchTerm");
    currentParams.delete("ignoreIrrelevant");
    const queryString = currentParams.toString();
    router.push(`${pathname}?${queryString}`);
  };

  const handleKeyPress = (event: React.KeyboardEvent) => {
    if (event.key === "Enter") {
      onSearchClick();
    }
  };

  return (
    <Card
      elevation={6}
      variant="elevation"
      sx={{
        width: "100%",
        borderRadius: 3,
        overflow: "visible",
        border: `1px solid ${alpha(theme.palette.divider, 0.1)}`,
        background: `linear-gradient(135deg, ${alpha(
          theme.palette.background.paper,
          0.95,
        )} 0%, ${alpha(theme.palette.background.default, 0.8)} 100%)`,
      }}
    >
      <CardContent>
        <Stack spacing={3}>
          {title && (
            <Typography variant={"h5"} textAlign={"center"} fontWeight={"bold"}>
              {title}
            </Typography>
          )}
          {/* Search Input Section */}
          {!excludeSearchBar && (
            <Box
              sx={{
                position: "relative",
                borderRadius: 2,
                overflow: "hidden",
              }}
            >
              <TextField
                fullWidth
                placeholder="Введите поисковый запрос..."
                variant="outlined"
                value={searchTerm || ""}
                onChange={onSearchTermChange}
                onKeyPress={handleKeyPress}
                sx={{
                  "& .MuiOutlinedInput-root": {
                    borderRadius: 2,
                    backgroundColor: alpha(theme.palette.background.paper, 0.8),
                    "&:hover .MuiOutlinedInput-notchedOutline": {
                      borderColor: theme.palette.primary.main,
                    },
                    "&.Mui-focused .MuiOutlinedInput-notchedOutline": {
                      borderColor: theme.palette.primary.main,
                      borderWidth: 2,
                    },
                  },
                }}
                InputProps={{
                  startAdornment: (
                    <InputAdornment position="start">
                      <Search color="action" />
                    </InputAdornment>
                  ),
                  endAdornment: searchTerm && (
                    <InputAdornment position="end">
                      <IconButton
                        size="small"
                        onClick={() => setSearchTerm("")}
                        sx={{
                          color: theme.palette.text.secondary,
                          "&:hover": {
                            color: theme.palette.error.main,
                          },
                        }}
                      >
                        <Close fontSize="small" />
                      </IconButton>
                    </InputAdornment>
                  ),
                }}
              />
              <Button
                variant="contained"
                onClick={onSearchClick}
                sx={{
                  position: "absolute",
                  right: 8,
                  top: "50%",
                  transform: "translateY(-50%)",
                  borderRadius: 1.5,
                  px: 3,
                  py: 1,
                  textTransform: "none",
                  fontWeight: "bold",
                  boxShadow: 2,
                  "&:hover": {
                    boxShadow: 4,
                    transform: "translateY(-50%) scale(1.02)",
                  },
                  transition: "all 0.2s ease",
                }}
              >
                Поиск
              </Button>
            </Box>
          )}

          {/* Filters Section */}
          <Paper
            elevation={0}
            sx={{
              p: 2,
              borderRadius: 2,
              backgroundColor: alpha(theme.palette.primary.light, 0.05),
              border: `1px solid ${alpha(theme.palette.primary.main, 0.1)}`,
            }}
          >
            <Stack
              direction="row"
              spacing={2}
              alignItems="center"
              justifyContent={{ xs: "center", md: "space-between" }}
              flexWrap={"wrap"}
            >
              <Stack direction="row" spacing={1} alignItems="center">
                <FilterList color="primary" fontSize="small" />
                <Typography
                  variant="subtitle2"
                  fontWeight="bold"
                  color="primary"
                >
                  Фильтры
                </Typography>
              </Stack>

              <FormControlLabel
                control={
                  <Checkbox
                    checked={ignoreIrrelevant}
                    onChange={onIgnoreIrrelevantChanged}
                    sx={{
                      color: theme.palette.primary.main,
                      "&.Mui-checked": {
                        color: theme.palette.success.main,
                      },
                    }}
                  />
                }
                label={
                  <Typography variant="body2" fontWeight="medium">
                    Игнорировать неактуальные
                  </Typography>
                }
              />

              <Button
                size="small"
                startIcon={<ClearAll />}
                onClick={handleClearAll}
                sx={{
                  textTransform: "none",
                  color: theme.palette.text.secondary,
                  "&:hover": {
                    color: theme.palette.error.main,
                    backgroundColor: alpha(theme.palette.error.main, 0.1),
                  },
                }}
              >
                Сбросить
              </Button>
            </Stack>
          </Paper>

          {/* Active Search Term Display */}
          {currentSearchTerm && (
            <Fade in={!!currentSearchTerm}>
              <Paper
                elevation={0}
                sx={{
                  p: 2,
                  borderRadius: 2,
                  backgroundColor: alpha(theme.palette.info.light, 0.08),
                  border: `1px solid ${alpha(theme.palette.info.main, 0.2)}`,
                }}
              >
                <Stack
                  direction="row"
                  spacing={2}
                  alignItems="center"
                  justifyContent="space-between"
                >
                  <Stack direction="row" spacing={1} alignItems="center">
                    <Chip
                      label="Активный запрос"
                      size="small"
                      color="info"
                      variant="outlined"
                      sx={{ fontWeight: "bold" }}
                    />
                    <Typography
                      variant="body1"
                      fontWeight="medium"
                      sx={{
                        color: theme.palette.info.dark,
                        wordBreak: "break-word",
                      }}
                    >
                      {currentSearchTerm}
                    </Typography>
                  </Stack>
                  <IconButton
                    size="small"
                    onClick={onCloseClick}
                    sx={{
                      color: theme.palette.error.main,
                      backgroundColor: alpha(theme.palette.error.main, 0.1),
                      "&:hover": {
                        backgroundColor: alpha(theme.palette.error.main, 0.2),
                      },
                    }}
                  >
                    <Close fontSize="small" />
                  </IconButton>
                </Stack>
              </Paper>
            </Fade>
          )}

          {/* Divider */}
          {children && (
            <Divider sx={{ my: 1 }}>
              <Chip
                label="Дополнительные функции"
                size="small"
                sx={{
                  fontWeight: "bold",
                  backgroundColor: alpha(theme.palette.primary.main, 0.1),
                  color: theme.palette.primary.dark,
                }}
              />
            </Divider>
          )}

          {/* Children Section */}
          {children && (
            <Slide direction="up" in={!!children} mountOnEnter unmountOnExit>
              <Paper
                elevation={0}
                sx={{
                  p: 3,
                  borderRadius: 2,
                  backgroundColor: alpha(theme.palette.background.paper, 0.7),
                  border: `1px dashed ${alpha(
                    theme.palette.primary.main,
                    0.3,
                  )}`,
                }}
              >
                <Stack spacing={2}>
                  <Typography
                    variant="subtitle1"
                    fontWeight="bold"
                    textAlign="center"
                    color="primary"
                    sx={{
                      display: "flex",
                      alignItems: "center",
                      justifyContent: "center",
                      gap: 1,
                    }}
                  >
                    <span>⚙️</span>
                    <span>Функции</span>
                  </Typography>
                  <Stack
                    direction="row"
                    spacing={2}
                    justifyContent="center"
                    alignItems="center"
                    flexWrap="wrap"
                    useFlexGap
                  >
                    {children}
                  </Stack>
                </Stack>
              </Paper>
            </Slide>
          )}
        </Stack>
      </CardContent>
    </Card>
  );
};
