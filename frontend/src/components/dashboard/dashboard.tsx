import { Activity, AlertTriangle, CloudUpload, Database, HardDrive, Monitor, ShieldCheck } from "lucide-react";
import { StorageCard } from "./storage-card";

const metrics = [
  { label: "Sync Health", value: "99.9%", sub: "All devices healthy", icon: ShieldCheck },
  { label: "Online Devices", value: "18", sub: "4 NAS appliances", icon: Monitor },
  { label: "Recent Uploads", value: "284", sub: "Last 24 hours", icon: CloudUpload },
  { label: "Failed Syncs", value: "0", sub: "No intervention", icon: AlertTriangle }
];

export function Dashboard() {
  return (
    <div className="grid grid-cols-12 gap-5">
      <StorageCard />
      <section className="glass col-span-12 rounded-[28px] p-6 lg:col-span-4">
        <div className="mb-5 flex items-center justify-between">
          <h2 className="font-semibold">Activity Summary</h2>
          <Activity size={18} className="text-white/45" />
        </div>
        <div className="space-y-4">
          {["Finance vault shared with auditor", "ERP archive uploaded", "Device MacBook Pro synced", "Retention cleanup scheduled"].map((item) => (
            <div key={item} className="rounded-2xl border border-white/8 bg-white/[0.035] p-3 text-sm text-white/68">
              {item}
            </div>
          ))}
        </div>
      </section>

      {metrics.map((metric) => {
        const Icon = metric.icon;
        return (
          <section key={metric.label} className="glass col-span-12 rounded-3xl p-5 md:col-span-6 xl:col-span-3">
            <Icon size={18} className="text-white/45" />
            <div className="mt-5 text-3xl font-semibold tracking-[-0.03em]">{metric.value}</div>
            <div className="mt-1 text-sm text-white/50">{metric.label}</div>
            <div className="mt-4 text-xs text-white/35">{metric.sub}</div>
          </section>
        );
      })}

      <section className="glass col-span-12 rounded-[28px] p-6 lg:col-span-7">
        <h2 className="mb-4 font-semibold">Recent Vaults</h2>
        <div className="grid gap-3 md:grid-cols-3">
          {["Executive Vault", "Finance Team", "NAS Recovery"].map((name) => (
            <div key={name} className="rounded-2xl border border-white/8 bg-white/[0.035] p-4">
              <Database size={18} className="text-white/45" />
              <div className="mt-5 text-sm font-medium">{name}</div>
              <div className="mt-1 text-xs text-white/40">Encrypted, indexed, replicated</div>
            </div>
          ))}
        </div>
      </section>

      <section className="glass col-span-12 rounded-[28px] p-6 lg:col-span-5">
        <h2 className="mb-4 font-semibold">Quick Access Files</h2>
        <div className="space-y-3">
          {["Q4 board pack.pdf", "GST export.xlsx", "factory-backup.zip"].map((file) => (
            <div key={file} className="flex items-center justify-between rounded-2xl border border-white/8 bg-white/[0.035] p-3">
              <span className="text-sm">{file}</span>
              <HardDrive size={15} className="text-white/35" />
            </div>
          ))}
        </div>
      </section>
    </div>
  );
}
