import { MetadataRoute } from "next";

export default function sitemap(): MetadataRoute.Sitemap {
  return [
    { url: "https://oin.ng",            lastModified: new Date(), changeFrequency: "weekly",  priority: 1   },
    { url: "https://oin.ng/platform",   lastModified: new Date(), changeFrequency: "monthly", priority: 0.9 },
    { url: "https://oin.ng/community",  lastModified: new Date(), changeFrequency: "weekly",  priority: 0.9 },
    { url: "https://oin.ng/about",      lastModified: new Date(), changeFrequency: "monthly", priority: 0.8 },
    { url: "https://oin.ng/tracks",     lastModified: new Date(), changeFrequency: "monthly", priority: 0.8 },
    { url: "https://oin.ng/events",     lastModified: new Date(), changeFrequency: "weekly",  priority: 0.7 },
    { url: "https://oin.ng/blog",       lastModified: new Date(), changeFrequency: "weekly",  priority: 0.7 },
  ];
}
