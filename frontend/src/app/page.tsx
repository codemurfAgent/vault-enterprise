import { Dashboard } from "@/components/dashboard/dashboard";
import { Sidebar } from "@/components/layout/sidebar";
import { Topbar } from "@/components/layout/topbar";
import { VaultBrowser } from "@/components/vaults/vault-browser";

export default function Page() {
  return (
    <main className="min-h-screen bg-[radial-gradient(circle_at_20%_0%,rgba(255,255,255,.10),transparent_32rem),linear-gradient(135deg,#050506,#101012_54%,#070708)]">
      <div className="flex">
        <Sidebar />
        <section className="min-w-0 flex-1 px-5 pb-10 lg:px-8">
          <Topbar />
          <div className="mx-auto max-w-[1440px] space-y-6">
            <Dashboard />
            <VaultBrowser />
          </div>
        </section>
      </div>
    </main>
  );
}
