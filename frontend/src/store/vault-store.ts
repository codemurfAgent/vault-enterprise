import { create } from "zustand";

export type VaultView = "grid" | "list";

type VaultState = {
  sidebarCollapsed: boolean;
  view: VaultView;
  commandOpen: boolean;
  setSidebarCollapsed(value: boolean): void;
  setView(view: VaultView): void;
  setCommandOpen(value: boolean): void;
};

export const useVaultStore = create<VaultState>((set) => ({
  sidebarCollapsed: false,
  view: "grid",
  commandOpen: false,
  setSidebarCollapsed: (value) => set({ sidebarCollapsed: value }),
  setView: (view) => set({ view }),
  setCommandOpen: (value) => set({ commandOpen: value })
}));
