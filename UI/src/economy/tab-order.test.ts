import { describe, expect, it } from "vitest";
import { isEconomyTabSet, orderEconomyTabs } from "./tab-order";

const FEATURES = ["City Budget", "Loan", "Taxation", "Service Budgets", "Production Panel", "Recreation Panel"];
const tab = (id: number) => ({ props: { tab: id, feature: FEATURES[id] } });
const ids = (xs: any[]) => xs.map((x) => x.props.tab);

describe("orderEconomyTabs", () => {
  it("reorders the five economy tabs to Budget, Taxation, Services, Production, Loan", () => {
    expect(ids(orderEconomyTabs([0, 1, 2, 3, 4].map(tab)))).toEqual([0, 2, 3, 4, 1]);
  });

  it("orders 1.7's Recreation tab (Park Adventures) with the city-only tabs, before Loan", () => {
    expect(ids(orderEconomyTabs([0, 1, 2, 3, 4, 5].map(tab)))).toEqual([0, 2, 3, 4, 5, 1]);
  });

  it("orders a Loan-less set", () => {
    expect(ids(orderEconomyTabs([0, 2, 3, 4].map(tab)))).toEqual([0, 2, 3, 4]);
  });

  it("leaves a foreign set untouched", () => {
    const foreign = [{ props: { tab: 1, feature: "Other" } }, { props: { tab: 0, feature: "Thing" } }];
    expect(orderEconomyTabs(foreign)).toBe(foreign);
    const noTab = [{ props: {} }, { props: {} }];
    expect(orderEconomyTabs(noTab)).toBe(noTab);
  });

  it("recognises the economy tab set, Loan-less too, and nothing else", () => {
    expect(isEconomyTabSet([0, 1, 2, 3, 4].map(tab))).toBe(true);
    expect(isEconomyTabSet([0, 2, 3, 4].map(tab))).toBe(true);
    expect(isEconomyTabSet([0, 1, 2, 3, 4, 5].map(tab))).toBe(true);
    expect(isEconomyTabSet([...[0, 1, 2, 3, 4].map(tab), { props: { tab: 6, feature: "Recreation Panel" } }])).toBe(false);
    expect(isEconomyTabSet([{ props: { tab: 1, feature: "Other" } }])).toBe(false);
    expect(isEconomyTabSet([tab(0), tab(0)])).toBe(false);
    expect(isEconomyTabSet([])).toBe(false);
    expect(isEconomyTabSet("text")).toBe(false);
  });

  it("does not mutate the input", () => {
    const input = [0, 1, 2, 3, 4].map(tab);
    orderEconomyTabs(input);
    expect(ids(input)).toEqual([0, 1, 2, 3, 4]);
  });
});
