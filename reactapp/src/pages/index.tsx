import BasicCard from "../components/Card";
import { MenuItem } from "../components/MenuLayoutComponent"

export default function Home() {
    const menuItems: MenuItem[] = [
        { title: "Blog", relativeUrl: "/blog" },
        { title: "Læringsplan", relativeUrl: "/laeringsplan" },
        { title: "Projekt i samarbejde med Nolek", relativeUrl: "/projekt" },
        { title: "Reverse proxy", relativeUrl: "/reverse-proxy" },
        { title: "Læringsmål", relativeUrl: "/laeringsmaal" },
        { title: "Litteratur", relativeUrl: "/litteratur" }];

    return <>
        <div style={{
            display: "flex",
            justifyContent: "space-between",
            width: "1200px"
        }}>
            {menuItems.map((menuItem) =>
                <a href={menuItem.relativeUrl}>
                    <h2>
                        {menuItem.title}
                    </h2>
                </a>)}
        </div>

        <div style={{
            display: "flex",
            flexDirection: "column",
            alignItems: "center"
        }}>
            <h1 style={{
                marginTop: "300px",
                marginBottom: "100px",
                //fontWeight: "normal"
            }}>
                Projekter
                {/*Klik på et af projekterne nedenfor for at se kildekoden*/}
            </h1>
            <div style={{
                display: "flex",
                justifyContent: "space-around",
                width: "700px"
            }}>
                <BasicCard
                    projectName="Portfolio"
                    tags="React, ASP.NET Core"
                    link="https://github.com/jarianega/Portfolio" />
                <BasicCard
                    projectName="Prototype"
                    tags="YARP, ML.NET"
                    link="https://github.com/jarianega/Prototype" />
            </div>
        </div>
    </>
}
