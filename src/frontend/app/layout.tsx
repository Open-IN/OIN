import type { Metadata } from "next";

export const metadata: Metadata = {
  title: "AI Learning Platform",
  description: "Learn by building. Build to ship.",
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      <body>{children}</body>
    </html>
  );
}
