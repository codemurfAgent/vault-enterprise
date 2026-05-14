"use client";

import {
  Activity,
  ArchiveRestore,
  CloudUpload,
  Database,
  Headphones,
  Home,
  KeyRound,
  Monitor,
  Settings,
  Share2
} from "lucide-react";
import { cn } from "@/lib/utils";

const items = [
  { id: "home", label: "Home", icon: Home },
  { id: "vaults", label: "Vaults", icon: Database },
  { id: "shared", label: "Shared", icon: Share2 },
  { id: "transfers", label: "Transfers", icon: CloudUpload },
  { id: "activity", label: "Activity", icon: Activity },
  { id: "archive", label: "Archive", icon: ArchiveRestore },
  { id: "devices", label: "Devices", icon: Monitor },
  { id: "security", label: "Security", icon: KeyRound },
  { id: "support", label: "Support", icon: Headphones },
  { id: "settings", label: "Settings", icon: Settings }
] as const;

export function Sidebar({ active = "home" }: { active?: string }) {
  return (
    <aside className="sticky top-0 hidden h-screen w-[272px] shrink-0 border-r border-white/10 bg-black/35 p-5 backdrop-blur-2xl lg:flex lg:flex-col">
      <div className="mb-8 flex items-center gap-3">
        <div className="grid size-10 place-items-center rounded-2xl bg-white text-black shadow-2xl">V</div>
        <div>
          <div className="text-sm font-semibold text-white">Vault</div>
          <div className="text-xs text-white/45">Enterprise Storage</div>
        </div>
      </div>
      <nav className="grid gap-1">
        {items.map((item) => {
          const Icon = item.icon;
          return (
            <button
              key={item.id}
              className={cn(
                "flex h-10 items-center gap-3 rounded-xl px-3 text-sm font-medium text-white/58 transition hover:bg-white/8 hover:text-white",
                active === item.id && "bg-white/12 text-white"
              )}
            >
              <Icon size={17} />
              {item.label}
            </button>
          );
        })}
      </nav>
      <div className="mt-auto rounded-2xl border border-white/10 bg-white/[0.05] p-4">
        <div className="text-sm font-medium">Zero-trust mode</div>
        <div className="mt-1 text-xs leading-5 text-white/45">MFA, audit trails and encrypted metadata are active.</div>
      </div>
    </aside>
  );
}
