import { useState } from "react";
import './MenuLayoutComponent.css';

export default function MenuLayoutComponent(props: {
    children: React.ReactNode
}) {

    return <div>
        <MenuComponent />
        <h2
            style={{
                position: "absolute",
                top: "0px"
            }}
        >
            Portefølje Julie Gerdes
        </h2>
        {props.children}
    </div>
}

function MenuComponent() {
    const [isOpen, setIsOpen] = useState(false);

    return <div
        style={{
            position: "absolute",
            top: "0px",
            left: "0px",
            display: "flex"
        }}>
        {
            isOpen ?
                <>
                    <div className="menu">
                        <a href="blog">Blog</a>
                        <a href="laeringsplan">Læringsplan</a>
                        <a href="laeringsmaal">Læringsmål</a>
                        <a href="litteratur">Litteratur</a>
                    </div>
                    <button
                        style={{
                            placeSelf: "flex-start"
                        }}
                        onClick={() => setIsOpen(false)}>
                        X
                    </button>
                </>
                :
                <button
                    onClick={() => setIsOpen(true)}>
                    ☰
                </button>
        }
    </div>
}
