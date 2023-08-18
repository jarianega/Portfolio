import { useEffect, useState } from "react";

export function useGetRequest<T>(relativeUrl: string, defaultValue: T) {
    const [data, setData] = useState<T>(defaultValue);

    useEffect(() => {
        async function fetchData() {
            const response = await fetch(`https://localhost:7207/${relativeUrl}`);
            setData(await response.json());
        }

        fetchData();
    }, []);

    return data;
}
