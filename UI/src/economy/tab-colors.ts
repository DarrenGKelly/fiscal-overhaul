// Pure logic for the Economy tab bar's per-tab colours (Options > Tab colours) and its narrow tabs (six tabs beside the
// district picker). Both are classes on the zero-size marker just before Budget (economy-tab-bar.tsx), which the
// stylesheet carries to each tab with `+ button` chains (economy-tab-bar.module.scss): vanilla's tab elements take no
// props of ours, and `+` is the sibling selector proven in Gameface. No game imports, so vitest runs it in Node.

/** The palette keys, as Mod/Logic/TabColours.cs sends them; the stylesheet has a rule set for each. */
export const TAB_COLOR_KEYS = [
  "blue",
  "lightgreen",
  "red",
  "yellow",
  "purple",
  "darkgreen",
  "orange",
  "teal",
  "pink",
  "cyan",
  "brown",
  "grey",
] as const;

/** Vanilla's tab ids (as header-picker.ts TAB): 0 Budget, 1 Loan, 2 Taxation, 3 Services, 4 Production, 5 Recreation. */
const TAB_COUNT = 6;

/**
 * The `tabColors` payload as a colour key per vanilla tab id, or null while the colours are off (empty payload) or for
 * a malformed one. An unknown key leaves that tab vanilla (null).
 */
export function parseTabColors(payload: string | null | undefined): (string | null)[] | null {
  if (!payload) return null;
  const keys = payload.split(",");
  if (keys.length !== TAB_COUNT) return null;
  return keys.map((k) => ((TAB_COLOR_KEYS as readonly string[]).includes(k) ? k : null));
}

/**
 * The marker's colour classes, `p<n>-<key>` for the tab at position n (1-based, in the rendered order), plus
 * `s<n>-<key>` for the selected one (its brighter look: in game a `.selected` on the tab itself, at the end of a `+`
 * chain, never matched, so the marker names it), from the tab ids as rendered (`order`), the divider's place
 * (`dividerAt`: how many tabs come before it) and the selected tab id. The stylesheet's chains reach position n through
 * 3 tabs, the divider, then the rest, so any other layout gets no colours.
 */
export function tabColorClasses(order: number[], dividerAt: number, colors: (string | null)[] | null, selectedTab: number | null = null): string[] {
  if (!colors || dividerAt !== 3 || order.length > TAB_COUNT) return [];
  return order.flatMap((tab, i) => {
    const key = colors[tab];
    if (!key) return [];
    return tab === selectedTab ? [`p${i + 1}-${key}`, `s${i + 1}-${key}`] : [`p${i + 1}-${key}`];
  });
}

/**
 * Whether the tabs must be narrow: the picker's room is reserved and there are six tabs (1.7's Recreation, with Park
 * Adventures). The row [picker | 6 tabs] at vanilla's 200rem minimum ran past the bar and Gameface blew every tab up
 * to a blank strip (issue #104); at the narrow width it fits.
 */
export function narrowTabs(reserved: boolean, tabCount: number): boolean {
  return reserved && tabCount >= TAB_COUNT;
}

/**
 * The bar's room, in rem: what the row [picker | tabs] must fit. Measured in game at 16:9: [picker | 5 tabs], 1424rem,
 * just fits (the screenshots of v1.3.2); six tabs at 200rem (1630rem) did not.
 */
export const ROW_REM = 1430;

/** The row's width in rem for `tabs` tabs of `tabWidth`, with the picker's room and the divider's gap. */
export function rowWidthRem(tabs: number, tabWidth: number, pickerRoom: number, tabGap: number, dividerGap: number): number {
  return pickerRoom + tabs * tabWidth + Math.max(0, tabs - 1) * tabGap + dividerGap;
}

