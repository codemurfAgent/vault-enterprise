import * as React from "react";
import { cn } from "@/lib/utils";

type ButtonProps = React.ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: "primary" | "ghost" | "glass";
};

export function Button({ className, variant = "glass", ...props }: ButtonProps) {
  const variants = {
    primary: "bg-white text-black hover:bg-white/90",
    ghost: "bg-transparent text-white/70 hover:bg-white/10 hover:text-white",
    glass: "border border-white/10 bg-white/[0.07] text-white hover:bg-white/[0.11]"
  };

  return (
    <button
      className={cn(
        "focus-ring inline-flex h-10 items-center justify-center gap-2 rounded-xl px-4 text-sm font-medium transition",
        variants[variant],
        className
      )}
      {...props}
    />
  );
}
