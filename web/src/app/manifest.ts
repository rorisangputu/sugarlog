import type { MetadataRoute } from "next";


export default function manifest(): MetadataRoute.Manifest {
  return {
    name: "Sugar Log",
    short_name: "Sugar Log",
    description: "A simple place to log and review glucose readings.",
    start_url: "/",
    display: "standalone",
    background_color: "#ffffff",
    theme_color: "#155e75",
  };
}
