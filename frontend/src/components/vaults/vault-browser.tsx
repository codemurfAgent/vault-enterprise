"use client";

import { motion } from "framer-motion";
import { FileText, Folder, Grid2X2, List, Upload } from "lucide-react";
import { Button } from "@/components/ui/button";
import { useVaultStore } from "@/store/vault-store";

const files = [
  "Annual report.pdf",
  "Client contracts.zip",
  "ERP export.sql",
  "CCTV manifest.json",
  "Design source.psd",
  "Architecture.dwg"
];

export function VaultBrowser() {
  const view = useVaultStore((state) => state.view);
  const setView = useVaultStore((state) => state.setView);

  return (
    <section className="glass rounded-[28px] p-6">
      <div className="mb-5 flex flex-wrap items-center justify-between gap-3">
        <div>
          <h2 className="text-xl font-semibold">All Vaults</h2>
          <p className="mt-1 text-sm text-white/42">Private, team, favorite and offline vaults.</p>
        </div>
        <div className="flex items-center gap-2">
          <Button variant="glass" onClick={() => setView("grid")}><Grid2X2 size={16} /></Button>
          <Button variant="glass" onClick={() => setView("list")}><List size={16} /></Button>
          <Button variant="primary"><Upload size={16} /> Upload</Button>
        </div>
      </div>

      <div className="mb-5 flex items-center gap-2 text-sm text-white/45">
        <span>Vault</span><span>/</span><span>Team</span><span>/</span><span className="text-white">Finance</span>
      </div>

      <div className={view === "grid" ? "grid grid-cols-2 gap-4 md:grid-cols-3 xl:grid-cols-5" : "space-y-2"}>
        {["Invoices", "ERP", "Legal"].map((folder) => (
          <motion.div layout key={folder} className="rounded-3xl border border-white/8 bg-white/[0.04] p-4">
            <Folder size={32} />
            <div className="mt-8 text-sm font-medium">{folder}</div>
            <div className="text-xs text-white/35">Team folder</div>
          </motion.div>
        ))}
        {files.map((file) => (
          <motion.div layout key={file} className="rounded-3xl border border-white/8 bg-white/[0.04] p-4">
            <FileText size={30} className="text-white/70" />
            <div className="mt-8 line-clamp-2 text-sm font-medium">{file}</div>
            <div className="text-xs text-white/35">Versioned</div>
          </motion.div>
        ))}
      </div>
    </section>
  );
}
