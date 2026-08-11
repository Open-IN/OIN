import type { Config } from "tailwindcss";

const config: Config = {
  content: ["./app/**/*.{ts,tsx}", "./components/**/*.{ts,tsx}"],
  theme: {
    extend: {
      fontFamily: {
        sans: ["var(--font-plus-jakarta)", "sans-serif"],
      },
      colors: {
        oin: {
          bg:       "#0B1A10",
          "bg-mid": "#0F2318",
          "bg-light": "#142B1C",
          card:     "#1A2E1E",
          border:   "rgba(34,197,94,0.18)",
          green:    "#22C55E",
          yellow:   "#FACC15",
          teal:     "#2DD4BF",
          purple:   "#A78BFA",
          text:     "#F0FDF4",
          muted:    "#86EFAC",
          dim:      "#4ADE80",
          dark:     "#0B1A10",
        },
      },
      borderRadius: {
        badge:  "4px",
        card:   "12px",
        input:  "8px",
        pill:   "20px",
        modal:  "16px",
      },
      spacing: {
        section:    "120px",
        "section-m": "64px",
      },
      maxWidth: {
        container: "1100px",
        prose:     "560px",
      },
      lineHeight: {
        tight:   "1.15",
        normal:  "1.6",
        relaxed: "1.7",
      },
    },
  },
  plugins: [],
};

export default config;
