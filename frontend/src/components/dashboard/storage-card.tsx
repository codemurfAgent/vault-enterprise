export function StorageCard() {
  return (
    <section className="glass col-span-12 rounded-[28px] p-7 lg:col-span-8">
      <div className="text-xs font-semibold uppercase tracking-[0.18em] text-white/45">Storage Usage</div>
      <div className="mt-4 flex items-end justify-between gap-8">
        <div>
          <div className="text-6xl font-semibold tracking-[-0.04em]">7.8 TB</div>
          <p className="mt-3 max-w-xl text-sm leading-6 text-white/48">Securely stored across private vaults, team vaults, snapshots and cloud replication targets.</p>
        </div>
        <div className="grid size-40 place-items-center rounded-full border border-white/10 bg-white/[0.04]">
          <div className="grid size-28 place-items-center rounded-full border-[12px] border-white/80 text-sm font-semibold">62%</div>
        </div>
      </div>
      <div className="mt-7 h-2 overflow-hidden rounded-full bg-white/10">
        <div className="h-full w-[62%] rounded-full bg-white" />
      </div>
    </section>
  );
}
