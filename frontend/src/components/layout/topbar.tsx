"use client";

import { Command, Search, Upload } from "lucide-react";
import { Button } from "@/components/ui/button";
import { useVaultStore } from "@/store/vault-store";

export function Topbar() {
  const setCommandOpen = useVaultStore((state) => state.setCommandOpen);

  return (
    <header className="flex h-20 items-center justify-between gap-5">
      <div className="glass flex h-12 min-w-0 flex-1 items-center gap-3 rounded-2xl px-4">
        <Search size={18} className="text-white/45" />
        <input
          className="h-full min-w-0 flex-1 bg-transparent text-sm text-white outline-none placeholder:text-white/35"
          placeholder="Search vaults, files, devices, transfers..."
        />
        <button onClick={() => setCommandOpen(true)} className="hidden items-center gap-2 rounded-lg border border-white/10 px-2 py-1 text-xs text-white/45 md:flex">
          <Command size={13} /> K
        </button>
      </div>
      <Button variant="primary">
        <Upload size={16} /> Upload
      </Button>
    </header>
  );
}
