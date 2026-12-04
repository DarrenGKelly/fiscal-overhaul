import { readFileSync } from "fs";
import { join } from "path";
import { describe, expect, it } from "vitest";
import { narrowTabs, parseTabColors, ROW_REM, rowWidthRem, TAB_COLOR_KEYS, tabColorClasses } from "./tab-colors";

const scss = readFileSync(join(__dirname, "economy-tab-bar.module.scss"), "utf8");
const csharp = readFileSync(join(__dirname, "../../../Mod/Logic/TabColours.cs"), "utf8");
const rem = (name: string) => Number(new RegExp(`\\$${name}:\\s*([\\d.]+)rem`).exec(scss)?.[1] ?? NaN);

// Vanilla tab ids: 0 Budget, 1 Loan, 2 Taxation, 3 Services, 4 Production, 5 Recreation. Our order with Recreation.
const SIX = [0, 2, 3, 4, 5, 1];
const DEFAULTS = "blue,purple,lightgreen,red,yellow,darkgreen";

describe("parseTabColors", () => {
  it("reads a key per tab id", () => expect(parseTabColors(DEFAULTS)).toEqual(["blue", "purple", "lightgreen", "red", "yellow", "darkgreen"]));
  it("is null while off or malformed", () => {
    expect(parseTabColors("")).toBeNull();
    expect(parseTabColors(null)).toBeNull();
    expect(parseTabColors("blue,red")).toBeNull();
  });
  it("leaves an unknown key's tab vanilla", () => expect(parseTabColors("blue,purple,lightgreen,red,yellow,magenta")?.[5]).toBeNull());
});

describe("tabColorClasses", () => {
  it("names each tab's colour by its rendered place", () => {
    expect(tabColorClasses(SIX, 3, parseTabColors(DEFAULTS))).toEqual([
      "p1-blue",
      "p2-lightgreen",
      "p3-red",
      "p4-yellow",
      "p5-darkgreen",
      "p6-purple",
    ]);
  });
  it("names the selected tab's brighter look on the marker too", () => {
    expect(tabColorClasses(SIX, 3, parseTabColors(DEFAULTS), 5)).toContain("s5-darkgreen");
    expect(tabColorClasses(SIX, 3, parseTabColors(DEFAULTS), 5).filter((c) => c.startsWith("s"))).toEqual(["s5-darkgreen"]);
    expect(tabColorClasses(SIX, 3, parseTabColors(DEFAULTS)).some((c) => c.startsWith("s"))).toBe(false);
  });
  it("follows the tabs without Recreation: Loans moves up to the 5th place", () => {
    expect(tabColorClasses([0, 2, 3, 4, 1], 3, parseTabColors(DEFAULTS))).toEqual(["p1-blue", "p2-lightgreen", "p3-red", "p4-yellow", "p5-purple"]);
  });
  it("gives nothing while off, or for a layout the stylesheet's chains don't reach", () => {
    expect(tabColorClasses(SIX, 3, null)).toEqual([]);
    expect(tabColorClasses(SIX, -1, parseTabColors(DEFAULTS))).toEqual([]);
  });
});

describe("narrowTabs", () => {
  it("narrows six tabs beside the picker", () => expect(narrowTabs(true, 6)).toBe(true));
  it("keeps vanilla widths with five tabs, or without the picker", () => {
    expect(narrowTabs(true, 5)).toBe(false);
    expect(narrowTabs(false, 6)).toBe(false);
  });
});

// Issue #104: [picker | 6 tabs] at vanilla's 200rem ran past the bar; the narrow width fits. Tab gap 6rem (vanilla
// --gap4, measured), the divider's gap and the picker's room from the stylesheet.
describe("the row fits the bar", () => {
  const room = rem("picker-width") + rem("picker-gap");
  it("six narrow tabs fit beside the picker", () => expect(rowWidthRem(6, rem("narrow-tab"), room, 6, rem("divider-gap"))).toBeLessThanOrEqual(ROW_REM));
  it("six vanilla-width tabs did not", () => expect(rowWidthRem(6, 200, room, 6, rem("divider-gap"))).toBeGreaterThan(ROW_REM));
  it("five vanilla-width tabs still fit", () => expect(rowWidthRem(5, 200, room, 6, rem("divider-gap"))).toBeLessThanOrEqual(ROW_REM));
});

describe("palette", () => {
  it("every key has a colour in the stylesheet and in the C# palette", () => {
    for (const k of TAB_COLOR_KEYS) {
      expect(scss).toMatch(new RegExp(`\\b${k}: \\(\\d+, \\d+, \\d+\\)`));
      expect(csharp).toContain(`"${k}"`);
    }
  });
  it("a selected tab is a brighter gradient of its own colour, over vanilla's accent", () => {
    const selected = /\.picker-room\.s#\{\$n\}-#\{\$key\} #\{\$chain\} \{([^}]*)\}/.exec(scss)?.[1] ?? "";
    expect(selected).not.toBe("");
    expect(scss).not.toMatch(/#\{\$chain\}\.selected/);
    expect(selected).toMatch(/linear-gradient\(mix\(white, rgb\(\$r, \$g, \$b\), \d+%\), rgb\(\$r, \$g, \$b\)\) !important/);
    expect(selected).not.toMatch(/accent/i);
  });
  it("the stylesheet reaches every place a tab can be in", () => {
    for (let n = 1; n <= 6; n++) expect(scss).toMatch(new RegExp(`\\n  ${n}: "`));
  });
});
