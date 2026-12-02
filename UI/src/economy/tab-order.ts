/**
 * Economy panel tab order: Budget, Taxation, Services, Production, Recreation, Loans, so the three district-aware tabs
 * sit together. Vanilla's order is Budget, Loan, Taxation, Services, Production, Recreation (the tab enum = 0..5 in the
 * game bundle; Recreation, game version 1.7.0f1, shows only with the Park Adventures DLC).
 */

/** Vanilla tab enum value -> position in our order. */
const ORDER: Record<number, number> = { 0: 0, 2: 1, 3: 2, 4: 3, 5: 4, 1: 5 };

/** The economy panel's `feature` names, by tab id (EconomyPanel's tab list in the game bundle). */
const FEATURES: Record<number, string> = {
  0: "City Budget",
  1: "Loan",
  2: "Taxation",
  3: "Service Budgets",
  4: "Production Panel",
  5: "Recreation Panel",
};

/**
 * The children in our order, or the same array when they are not the economy tab set (every child must carry a
 * numeric props.tab and the matching props.feature). Orders by `tab` id, never by position: vanilla indexes its
 * features by enum value, so only the render order changes. Vanilla drops Loan in some modes; that set still orders.
 */
export function orderEconomyTabs<T extends { props?: any }>(children: T[]): T[] {
  if (!isEconomyTabSet(children)) return children;
  return [...children].sort((a, b) => ORDER[a.props.tab] - ORDER[b.props.tab]);
}

/** True when `children` are the Economy panel's tabs: each carries a numeric props.tab, once, with its props.feature. */
export function isEconomyTabSet(children: unknown): children is { props: any }[] {
  if (!Array.isArray(children) || children.length === 0) return false;
  const seen = new Set<number>();
  for (const c of children) {
    const tab = c?.props?.tab;
    if (typeof tab !== "number" || FEATURES[tab] !== c.props.feature || seen.has(tab)) return false;
    seen.add(tab);
  }
  return true;
}
