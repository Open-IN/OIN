import type { Metadata } from "next";
import { Plus_Jakarta_Sans } from "next/font/google";
import "./globals.css";

const font = Plus_Jakarta_Sans({
  subsets: ["latin"],
  weight: ["400", "500", "700", "800"],
  display: "swap",
  variable: "--font-plus-jakarta",
});

export const metadata: Metadata = {
  metadataBase: new URL("https://oin.ng"),
  title: {
    default: "Open Intelligence Network — Build Your Tech Career in Africa",
    template: "%s | Open Intelligence Network",
  },
  description:
    "OIN is an open-source AI community founded by 25 tech professionals. Mentorship, real projects, and AI-powered learning for aspiring tech builders across Africa.",
  keywords: [
    "tech career Africa",
    "learn to code Nigeria",
    "open source community Nigeria",
    "AI community Africa",
    "tech mentorship Nigeria",
    "software development Nigeria",
    "product management Africa",
    "Open Intelligence Network",
    "OIN community",
    "tech jobs Nigeria",
  ],
  authors: [{ name: "Open Intelligence Network", url: "https://oin.ng/about" }],
  creator: "Open Intelligence Network",
  publisher: "Open Intelligence Network",
  robots: {
    index: true,
    follow: true,
    googleBot: {
      index: true,
      follow: true,
      "max-video-preview": -1,
      "max-image-preview": "large",
      "max-snippet": -1,
    },
  },
  openGraph: {
    type: "website",
    locale: "en_GB",
    url: "https://oin.ng",
    siteName: "Open Intelligence Network",
    title: "Open Intelligence Network — Build Your Tech Career in Africa",
    description:
      "Mentorship, open source projects, and AI-powered learning for aspiring tech professionals across Africa. Founded by 25 industry professionals.",
    images: [{ url: "/og-default.png", width: 1200, height: 630, alt: "Open Intelligence Network" }],
  },
  twitter: {
    card: "summary_large_image",
    title: "Open Intelligence Network — Build Your Tech Career in Africa",
    description: "Mentorship, open source projects, and AI-powered learning for aspiring tech professionals across Africa.",
    images: ["/og-default.png"],
    creator: "@oin_community",
  },
  alternates: { canonical: "https://oin.ng" },
};

const organizationSchema = {
  "@context": "https://schema.org",
  "@type": "Organization",
  name: "Open Intelligence Network",
  alternateName: "OIN",
  url: "https://oin.ng",
  logo: "https://oin.ng/logo.png",
  foundingDate: "2026",
  description:
    "An open-source AI community providing mentorship, real project experience, and AI-powered learning for aspiring tech professionals across Africa.",
  sameAs: [
    "https://github.com/open-intelligence-network",
    "https://twitter.com/oin_community",
    "https://linkedin.com/company/open-intelligence-network",
  ],
  contactPoint: {
    "@type": "ContactPoint",
    email: "hello@oin.ng",
    contactType: "community support",
  },
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en" className={font.variable}>
      <head>
        <script
          type="application/ld+json"
          dangerouslySetInnerHTML={{ __html: JSON.stringify(organizationSchema) }}
        />
      </head>
      <body>{children}</body>
    </html>
  );
}
