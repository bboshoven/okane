/// <reference types="node" />
import assert from "node:assert/strict";
import { test } from "node:test";
import { addMonths } from "date-fns";
import { budgetRows, labelRows, parseDate, transactionsBetween } from "../src/lib/overview.ts";
import type { Pool } from "../src/api/pools.ts";
import type { Transaction } from "../src/api/transactions.ts";

const budget = (overrides: Partial<Pool> = {}): Pool => ({
  id: "budget", name: "Groceries", amount: 310, startsAt: "2026-01-01",
  type: "Expense", labels: [], period: "P1M", interval: 1, intervalType: "Months", ...overrides,
});
const transaction = (overrides: Partial<Transaction> = {}): Transaction => ({
  id: "transaction", poolId: "budget", amount: -20, at: "2026-01-15", labels: [],
  accountId: "account", accountName: "Bank", accountNumber: "1", description: "Food",
  destinationAccountId: "", destinationAccountName: "", destinationAccountNumber: "",
  changedAt: "", createdAt: "", deletedAt: "", ...overrides,
});
const from = parseDate("2026-01-01");
const until = addMonths(from, 1);

test("month window includes the start, excludes the next month and deleted entries", () => {
  const entries = [transaction({ at: "2026-01-01" }), transaction({ at: "2026-01-31" }),
    transaction({ at: "2026-02-01" }), transaction({ at: "2025-12-31" }), transaction({ deletedAt: "2026-01-20" })];
  assert.equal(transactionsBetween(entries, from, until).length, 2);
});

test("monthly budget uses only this month's actual spending and nets refunds", () => {
  const [row] = budgetRows([budget()], [transaction(), transaction({ amount: 5 }), transaction({ at: "2025-12-31" })], from, until);
  assert.equal(row.target, 310);
  assert.equal(row.actual, 15);
  assert.equal(row.remaining, 295);
});

test("weekly targets include all full and partial cycles in the month", () => {
  const [row] = budgetRows([budget({ amount: 70, intervalType: "Weeks", interval: 1 })], [], from, until);
  assert.equal(row.target, 310);
});

test("yearly targets are allocated by overlap rather than charged in full", () => {
  const [row] = budgetRows([budget({ amount: 3650, intervalType: "Years", interval: 1 })], [], from, until);
  assert.equal(row.target, 310);
});

test("monthly targets stay whole when the selected month crosses unequal budget cycles", () => {
  for (const [startsAt, from, until] of [
    ["2026-01-01", "2026-11-25", "2026-12-25"],
    ["2026-01-01", "2026-12-25", "2027-01-25"],
    ["2026-01-15", "2026-02-01", "2026-03-01"],
    ["2024-01-31", "2024-02-29", "2024-03-31"],
  ]) {
    const [row] = budgetRows([budget({ startsAt })], [], parseDate(from), parseDate(until));
    assert.equal(row.target, 310);
  }
});

test("multi-month budgets contribute their monthly share", () => {
  const [row] = budgetRows([budget({ amount: 930, interval: 3, period: "P3M" })], [], from, until);
  assert.equal(row.target, 310);
});

test("monthly targets keep their full share in the starting and closing month", () => {
  const start = parseDate("2026-11-25");
  const end = parseDate("2026-12-25");
  const [newBudget] = budgetRows([budget({ name: "Addy", amount: 3, startsAt: "2026-12-01" })],
    [transaction({ amount: -3, at: "2026-12-01" })], start, end);
  assert.equal(newBudget.target, 3);
  assert.equal(newBudget.actual, 3);
  assert.equal(newBudget.remaining, 0);
  const [closedBudget] = budgetRows([budget({ amount: 300, closedAt: "2026-11-30" })], [], start, end);
  assert.equal(closedBudget.target, 300);
});

test("monthly budgets must overlap the selected period, including its start but excluding its end", () => {
  const start = parseDate("2026-11-25");
  const end = parseDate("2026-12-25");
  const rows = budgetRows([
    budget({ id: "starts-on-first", startsAt: "2026-11-25" }),
    budget({ id: "starts-on-last", startsAt: "2026-12-24" }),
    budget({ id: "future", startsAt: "2026-12-25" }),
    budget({ id: "closed-before", closedAt: "2026-11-24" }),
    budget({ id: "closes-on-first", closedAt: "2026-11-25" }),
  ], [], start, end);
  assert.deepEqual(rows.map((row) => [row.budget.id, row.target]), [
    ["starts-on-first", 310], ["starts-on-last", 310], ["closes-on-first", 310],
  ]);
});

test("one-off budgets keep their full target while active; future and closed budgets are excluded", () => {
  const rows = budgetRows([
    budget({ id: "one", period: "", interval: undefined, intervalType: undefined, startsAt: "2025-01-01" }),
    budget({ id: "future", startsAt: "2026-02-01" }), budget({ id: "closed", closedAt: "2025-12-31" }),
  ], [], from, until);
  assert.deepEqual(rows.map((row) => [row.budget.id, row.target]), [["one", 310]]);
});

test("closed budget targets include the closing day and past budget activity remains visible", () => {
  const rows = budgetRows([budget({ amount: 10, intervalType: "Days", period: "P1D", closedAt: "2026-01-10" })], [transaction()], from, until);
  assert.equal(rows[0].target, 100);
  const [inactive] = budgetRows([budget({ closedAt: "2025-12-31" })], [transaction()], from, until);
  assert.equal(inactive.target, 0);
  assert.equal(inactive.actual, 20);
});

test("transfers count once for savings and income budget progress", () => {
  const entries = [transaction({ destinationAccountId: "savings", amount: -50 }), transaction({ destinationAccountId: "bank", amount: 50 })];
  assert.equal(budgetRows([budget({ type: "Savings" })], entries, from, until)[0].actual, 50);
  assert.equal(budgetRows([budget({ type: "Income" })], entries, from, until)[0].actual, 50);
});

test("labels exclude income and internal transfers, deduplicate labels, and keep unlabelled spending", () => {
  const rows = labelRows([
    transaction({ labels: ["Food", "Home", "Food"] }), transaction({ amount: -5 }),
    transaction({ amount: 10, labels: ["Food"] }), transaction({ destinationAccountId: "savings", labels: ["Transfer"] }),
  ], from, until);
  assert.deepEqual(rows, [{ label: "Food", amount: 20, count: 1 }, { label: "Home", amount: 20, count: 1 }, { label: null, amount: 5, count: 1 }]);
});

test("daily allocation uses calendar days across daylight saving time", () => {
  const start = parseDate("2026-03-01");
  const [row] = budgetRows([budget({ startsAt: "2026-03-01", amount: 10, intervalType: "Days", interval: 1 })], [], start, addMonths(start, 1));
  assert.equal(row.target, 310);
});
