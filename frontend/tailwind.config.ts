import type { Config } from "tailwindcss";

const config: Config = {
  darkMode: ["class"],
  content: ["./src/**/*.{ts,tsx}"],
  theme: {
    extend: {
      fontFamily: {
        sans: ["var(--font-geist-sans)", "-apple-system", "BlinkMacSystemFont", "Segoe UI", "sans-serif"]
      },
      colors: {
        graphite: {
          950: "#050506",
          900: "#0b0b0c",
          800: "#141416",
          700: "#1f1f23",
          500: "#6e6e73",
          300: "#d1d1d6"
        }
      },
      boxShadow: {
        glass: "0 24px 70px rgba(0,0,0,.38)"
      }
    }
  },
  plugins: []
};

export default config;
