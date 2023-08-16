import { useState } from "react";
import './MenuLayoutComponent.css';

export default function MenuLayoutComponent(props: {
    children: React.ReactNode
}) {

    return <div>
        <MenuComponent />
        <div>
            Julie portefølje
        </div>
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
                        <a href="Blog">Blog</a>
                        <a href="Læringsplan">Læringsplan</a>
                        <a href="Læringsmål">Læringsmål</a>
                        <a href="Litteratur">Litteratur</a>
                    </div>
                    <button
                        style={{
                            placeSelf: "flex-start"
                        } }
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