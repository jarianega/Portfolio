import { useState } from "react";
import './MenuLayoutComponent.css';
import * as React from 'react';
import { styled, useTheme } from '@mui/material/styles';
import Box from '@mui/material/Box';
import Drawer from '@mui/material/Drawer';
import CssBaseline from '@mui/material/CssBaseline';
import MuiAppBar, { AppBarProps as MuiAppBarProps } from '@mui/material/AppBar';
import Toolbar from '@mui/material/Toolbar';
import List from '@mui/material/List';
import Typography from '@mui/material/Typography';
import Divider from '@mui/material/Divider';
import IconButton from '@mui/material/IconButton';
import MenuIcon from '@mui/icons-material/Menu';
import ChevronLeftIcon from '@mui/icons-material/ChevronLeft';
import ChevronRightIcon from '@mui/icons-material/ChevronRight';
import ListItem from '@mui/material/ListItem';
import ListItemButton from '@mui/material/ListItemButton';
import ListItemIcon from '@mui/material/ListItemIcon';
import ListItemText from '@mui/material/ListItemText';
import HomeIcon from '@mui/icons-material/Home';

export default function MenuLayoutComponent(props: {
    children: React.ReactNode
}) {

    return <PersistentDrawerLeft children={props.children} />
    //<div>
    //    <h2
    //        style={{
    //            position: "absolute",
    //            top: "0px",
    //            display: "flex"
    //        }}
    //    >
    //        Portefølje Julie Gerdes
    //    </h2>
    //    {props.children}
    //</div>
}

//function MenuComponent() {
//    const [isOpen, setIsOpen] = useState(false);

//    return
//    <div
//        style={{
//            position: "absolute",
//            top: "0px",
//            left: "0px",
//            display: "flex"
//        }}>
//        {
//            isOpen ?
//                <>
//                    <div className="menu">
//                        <a href="blog">Blog</a>
//                        <a href="laeringsplan">Læringsplan</a>
//                        <a href="laeringsmaal">Læringsmål</a>
//                        <a href="litteratur">Litteratur</a>
//                    </div>
//                    <button
//                        style={{
//                            placeSelf: "flex-start"
//                        }}
//                        onClick={() => setIsOpen(false)}>
//                        X
//                    </button>
//                </>
//                :
//                <button
//                    onClick={() => setIsOpen(true)}>
//                    ☰
//                </button>
//        }
//    </div>
//}



const drawerWidth = 240;

const Main = styled('main', { shouldForwardProp: (prop) => prop !== 'open' })<{
    open?: boolean;
}>(({ theme, open }) => ({
    flexGrow: 1,
    padding: theme.spacing(3),
    transition: theme.transitions.create('margin', {
        easing: theme.transitions.easing.sharp,
        duration: theme.transitions.duration.leavingScreen,
    }),
    marginLeft: `-${drawerWidth}px`,
    ...(open && {
        transition: theme.transitions.create('margin', {
            easing: theme.transitions.easing.easeOut,
            duration: theme.transitions.duration.enteringScreen,
        }),
        marginLeft: 0,
    }),
}));

interface AppBarProps extends MuiAppBarProps {
    open?: boolean;
}

const AppBar = styled(MuiAppBar, {
    shouldForwardProp: (prop) => prop !== 'open',
})<AppBarProps>(({ theme, open }) => ({
    transition: theme.transitions.create(['margin', 'width'], {
        easing: theme.transitions.easing.sharp,
        duration: theme.transitions.duration.leavingScreen,
    }),
    ...(open && {
        width: `calc(100% - ${drawerWidth}px)`,
        marginLeft: `${drawerWidth}px`,
        transition: theme.transitions.create(['margin', 'width'], {
            easing: theme.transitions.easing.easeOut,
            duration: theme.transitions.duration.enteringScreen,
        }),
    }),
}));

const DrawerHeader = styled('div')(({ theme }) => ({
    display: 'flex',
    alignItems: 'center',
    padding: theme.spacing(0, 1),
    // necessary for content to be below app bar
    ...theme.mixins.toolbar,
    justifyContent: 'flex-end',
}));

type MenuItem = {
    title: string,
    relativeUrl: string
};

function PersistentDrawerLeft(props: { children: React.ReactNode }) {
    const theme = useTheme();
    const [open, setOpen] = useState(false);

    const menuItems: MenuItem[] = [
        { title: "Hjem", relativeUrl: "/" },
        { title: "Blog", relativeUrl: "/blog" },
        { title: "Læringsplan", relativeUrl: "/laeringsplan" },
        { title: "Projekt i samarbejde med Nolek", relativeUrl: "/projekt" },
        { title: "Læringsmål", relativeUrl: "/laeringsmaal" },
        { title: "Litteratur", relativeUrl: "/litteratur" }
    ]

    const handleDrawerOpen = () => {
        setOpen(true);
    };

    const handleDrawerClose = () => {
        setOpen(false);
    };

    return (
        <Box sx={{ display: 'flex' }}>
            <CssBaseline />
            <AppBar position="fixed" open={open}>
                <Toolbar>
                    <IconButton
                        color="inherit"
                        aria-label="open drawer"
                        onClick={handleDrawerOpen}
                        edge="start"
                        sx={{ mr: 2, ...(open && { display: 'none' }) }}
                    >
                        <MenuIcon />
                    </IconButton>
                    <Typography variant="h6" noWrap component="div">
                        Portefølje Julie Gerdes
                    </Typography>
                </Toolbar>
            </AppBar>
            <Drawer
                sx={{
                    width: drawerWidth,
                    flexShrink: 0,
                    '& .MuiDrawer-paper': {
                        width: drawerWidth,
                        boxSizing: 'border-box',
                    },
                }}
                variant="persistent"
                anchor="left"
                open={open}
            >
                <DrawerHeader>
                    <IconButton onClick={handleDrawerClose}>
                        {theme.direction === 'ltr' ? <ChevronLeftIcon /> : <ChevronRightIcon />}
                    </IconButton>
                </DrawerHeader>
                <Divider />
                <List>
                    {menuItems.map((menuItem, index) => (
                        <ListItem key={menuItem.title} disablePadding>
                            <ListItemButton
                                href={menuItem.relativeUrl}>
                                <ListItemIcon>
                                    {index === 0 && <HomeIcon />}
                                </ListItemIcon>
                                <ListItemText primary={menuItem.title} />
                            </ListItemButton>
                        </ListItem>
                    ))}
                </List>
            </Drawer>
            <Main open={open}>
                <DrawerHeader />
                {props.children}
            </Main>
        </Box>
    );
}



