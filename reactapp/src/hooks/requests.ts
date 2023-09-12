import { useEffect, useState } from "react";

export function useGetRequest<T>(relativeUrl: string, defaultValue?: T) {
    const [data, setData] = useState<T | null | undefined>(defaultValue);

    useEffect(() => {
        async function fetchData() {
            const baseUrl = import.meta.env.MODE === "development" ?
                "https://localhost:7207" :
                "https://portfolio-jarianega.azurewebsites.net";
            const response = await fetch(`${baseUrl}/${relativeUrl}`);
            setData(await response.json());
        }

        fetchData();
    }, []);

    return data;
}
