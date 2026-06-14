"use client";

import * as React from "react";
import { styled, useTheme } from "@mui/material/styles";
import Box from "@mui/material/Box";
import Drawer from "@mui/material/Drawer";
import MuiAppBar, { AppBarProps as MuiAppBarProps } from "@mui/material/AppBar";
import Toolbar from "@mui/material/Toolbar";
import List from "@mui/material/List";
import Typography from "@mui/material/Typography";
import Divider from "@mui/material/Divider";
import IconButton from "@mui/material/IconButton";
import MenuIcon from "@mui/icons-material/Menu";
import ChevronLeftIcon from "@mui/icons-material/ChevronLeft";
import ChevronRightIcon from "@mui/icons-material/ChevronRight";
import ListItem from "@mui/material/ListItem";
import ListItemButton from "@mui/material/ListItemButton";
import ListItemIcon from "@mui/material/ListItemIcon";
import ListItemText from "@mui/material/ListItemText";
import {
  AccountBox,
  Biotech,
  Build,
  Group,
  GroupAdd,
  GroupAddTwoTone,
  Groups,
  Home,
  Login,
  Pending,
  Person4,
  Person4TwoTone,
  Science,
} from "@mui/icons-material";
import Link from "next/link";
import { Stack } from "@mui/material";
import { signIn, useSession } from "next-auth/react";

const drawerWidth = 240;

const Main = styled("main", { shouldForwardProp: (prop) => prop !== "open" })<{
  open?: boolean;
}>(({ theme }) => ({
  flexGrow: 1,
  padding: theme.spacing(3),
  transition: theme.transitions.create("margin", {
    easing: theme.transitions.easing.sharp,
    duration: theme.transitions.duration.leavingScreen,
  }),
  marginLeft: `-${drawerWidth}px`,
  variants: [
    {
      props: ({ open }) => open,
      style: {
        transition: theme.transitions.create("margin", {
          easing: theme.transitions.easing.easeOut,
          duration: theme.transitions.duration.enteringScreen,
        }),
        marginLeft: 0,
      },
    },
  ],
}));

interface AppBarProps extends MuiAppBarProps {
  open?: boolean;
}

const AppBar = styled(MuiAppBar, {
  shouldForwardProp: (prop) => prop !== "open",
})<AppBarProps>(({ theme }) => ({
  transition: theme.transitions.create(["margin", "width"], {
    easing: theme.transitions.easing.sharp,
    duration: theme.transitions.duration.leavingScreen,
  }),
  variants: [
    {
      props: ({ open }) => open,
      style: {
        width: `calc(100% - ${drawerWidth}px)`,
        marginLeft: `${drawerWidth}px`,
        transition: theme.transitions.create(["margin", "width"], {
          easing: theme.transitions.easing.easeOut,
          duration: theme.transitions.duration.enteringScreen,
        }),
      },
    },
  ],
}));

const DrawerHeader = styled("div")(({ theme }) => ({
  display: "flex",
  alignItems: "center",
  padding: theme.spacing(0, 1),
  ...theme.mixins.toolbar,
  justifyContent: "flex-end",
}));

interface HeaderProps {
  children: React.ReactNode;
}

export function Header({ children }: HeaderProps) {
  const { data: session } = useSession();

  const theme = useTheme();
  const [open, setOpen] = React.useState(false);

  const handleDrawerOpen = () => {
    setOpen(true);
  };

  const handleDrawerClose = () => {
    setOpen(false);
  };

  return (
    <Box sx={{ display: "flex" }}>
      <AppBar position="fixed" open={open}>
        <Toolbar sx={{ justifyContent: "space-between" }}>
          {open ? (
            <Pending />
          ) : (
            <IconButton
              color="inherit"
              aria-label="open drawer"
              onClick={handleDrawerOpen}
              edge="start"
              sx={[
                {
                  mr: 2,
                },
              ]}
            >
              <MenuIcon />
            </IconButton>
          )}
          <Stack
            direction={"row"}
            spacing={1}
            justifyContent={"center"}
            alignItems={"center"}
          >
            <Typography variant="h6" noWrap component="div">
              Dissertation Meetings
            </Typography>
            <Groups />
          </Stack>
        </Toolbar>
      </AppBar>
      <Drawer
        sx={{
          width: drawerWidth,
          flexShrink: 0,
          "& .MuiDrawer-paper": {
            width: drawerWidth,
            boxSizing: "border-box",
          },
        }}
        variant="persistent"
        anchor="left"
        open={open}
      >
        <DrawerHeader>
          <IconButton onClick={handleDrawerClose}>
            {theme.direction === "ltr" ? (
              <ChevronLeftIcon />
            ) : (
              <ChevronRightIcon />
            )}
          </IconButton>
        </DrawerHeader>
        <Divider />
        <List>
          <Link href={"/"}>
            <ListItem disablePadding>
              <ListItemButton>
                <ListItemIcon>
                  <Home />
                </ListItemIcon>
                <ListItemText primary={"Главная"} />
              </ListItemButton>
            </ListItem>
          </Link>
          {session ? (
            <>
              <Link href={"/profile"}>
                <ListItem disablePadding>
                  <ListItemButton>
                    <ListItemIcon>
                      <AccountBox />
                    </ListItemIcon>
                    <ListItemText
                      primary={session.user?.name}
                      sx={{ wordBreak: "break-word" }}
                    />
                  </ListItemButton>
                </ListItem>
              </Link>
              <Link href={"/science-fields"}>
                <ListItem disablePadding>
                  <ListItemButton>
                    <ListItemIcon>
                      <Science />
                    </ListItemIcon>
                    <ListItemText primary={"Области науки"} />
                  </ListItemButton>
                </ListItem>
              </Link>
              <Link href={"/science-branches"}>
                <ListItem disablePadding>
                  <ListItemButton>
                    <ListItemIcon>
                      <Biotech />
                    </ListItemIcon>
                    <ListItemText primary={"Отрасли науки"} />
                  </ListItemButton>
                </ListItem>
              </Link>
              <Link href={"/experts"}>
                <ListItem disablePadding>
                  <ListItemButton>
                    <ListItemIcon>
                      <Person4 />
                    </ListItemIcon>
                    <ListItemText primary={"Эксперты"} />
                  </ListItemButton>
                </ListItem>
              </Link>
              <Link href={"/researchers"}>
                <ListItem disablePadding>
                  <ListItemButton>
                    <ListItemIcon>
                      <Person4TwoTone />
                    </ListItemIcon>
                    <ListItemText primary={"Исследователи"} />
                  </ListItemButton>
                </ListItem>
              </Link>
              <Link href={"/councils"}>
                <ListItem disablePadding>
                  <ListItemButton>
                    <ListItemIcon>
                      <Group />
                    </ListItemIcon>
                    <ListItemText primary={"Диссертационные советы"} />
                  </ListItemButton>
                </ListItem>
              </Link>
              <Link href={"/council-member-roles"}>
                <ListItem disablePadding>
                  <ListItemButton>
                    <ListItemIcon>
                      <GroupAdd />
                    </ListItemIcon>
                    <ListItemText primary={"Роли участников совета"} />
                  </ListItemButton>
                </ListItem>
              </Link>
              <Link href={"/meeting-member-roles"}>
                <ListItem disablePadding>
                  <ListItemButton>
                    <ListItemIcon>
                      <GroupAddTwoTone />
                    </ListItemIcon>
                    <ListItemText primary={"Роли участников заседания"} />
                  </ListItemButton>
                </ListItem>
              </Link>
            </>
          ) : (
            <ListItem disablePadding>
              <ListItemButton onClick={() => signIn("keycloak")}>
                <ListItemIcon>
                  <Login />
                </ListItemIcon>
                <ListItemText primary={"Войти в аккаунт"} />
              </ListItemButton>
            </ListItem>
          )}
        </List>
      </Drawer>
      <Main open={open}>
        <DrawerHeader />
        {children}
      </Main>
    </Box>
  );
}
