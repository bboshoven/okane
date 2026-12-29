import { addDays, addMonths, addWeeks, addYears, differenceInCalendarDays } from "date-fns";
import type { Pool } from "../api/pools";
import type { Transaction } from "../api/transactions";

export function parseDate(value: string): Date {
  const [year, month, day] = value.slice(0, 10).split("-").map(Number);
  return new Date(year, month - 1, day);
}

export function transactionsBetween(transactions: Transaction[], from: Date, until: Date) {
  return transactions.filter((transaction) => {
    const date = parseDate(transaction.at);
    return !transaction.deletedAt && date >= from && date < until;
  });
}

function occurrence(budget: Pool, index: number) {
  const start = parseDate(budget.startsAt);
  const count = index * (budget.interval ?? 0);
  switch (budget.intervalType) {
    case "Days": return addDays(start, count);
    case "Weeks": return addWeeks(start, count);
    case "Months": return addMonths(start, count);
    case "Years": return addYears(start, count);
    default: return start;
  }
}

export function budgetRows(budgets: Pool[], transactions: Transaction[], from: Date, until: Date) {
  const selected = transactionsBetween(transactions, from, until);
  return budgets.flatMap((budget) => {
    const start = parseDate(budget.startsAt);
    // A closed budget remains active on its closing date.
    const end = budget.closedAt ? addDays(parseDate(budget.closedAt), 1) : until;
    const recurring = Boolean(budget.interval && budget.interval > 0 && budget.intervalType);
    let target = 0;
    let overlaps = false;

    if (!recurring) {
      overlaps = start < until && end > from;
      if (overlaps) target = budget.amount;
    } else if (budget.intervalType === "Months") {
      // A monthly commitment keeps its full share in any overview month where
      // it is active, including the month in which the budget starts or closes.
      const overlapStart = new Date(Math.max(from.getTime(), start.getTime()));
      const overlapEnd = new Date(Math.min(until.getTime(), end.getTime()));
      const days = differenceInCalendarDays(overlapEnd, overlapStart);
      overlaps = days > 0;
      if (overlaps) target = budget.amount / budget.interval!;
    } else {
      for (let index = 0; ; index++) {
        const cycleStart = occurrence(budget, index);
        if (cycleStart >= until || cycleStart >= end) break;
        const cycleEnd = occurrence(budget, index + 1);
        if (!(cycleEnd > cycleStart)) break;
        const overlapStart = new Date(Math.max(from.getTime(), cycleStart.getTime()));
        const overlapEnd = new Date(Math.min(until.getTime(), end.getTime(), cycleEnd.getTime()));
        const days = differenceInCalendarDays(overlapEnd, overlapStart);
        if (days > 0) {
          overlaps = true;
          target += budget.amount * days / differenceInCalendarDays(cycleEnd, cycleStart);
        }
      }
    }

    const actual = selected.filter((transaction) => transaction.poolId === budget.id)
      .reduce((total, transaction) => {
        // Transfers have mirrored entries; count only the relevant side for this budget.
        if (transaction.destinationAccountId && (budget.type === "Income" ? transaction.amount < 0 : transaction.amount > 0)) return total;
        return total + (budget.type === "Income" ? transaction.amount : -transaction.amount);
      }, 0);

    return overlaps || actual !== 0 ? [{ budget, target, actual, remaining: target - actual, recurring }] : [];
  }).sort((a, b) => a.budget.name.localeCompare(b.budget.name));
}

export function labelRows(transactions: Transaction[], from: Date, until: Date) {
  const groups = new Map<string | null, { label: string | null; amount: number; count: number }>();
  for (const transaction of transactionsBetween(transactions, from, until)) {
    if (transaction.amount >= 0 || transaction.destinationAccountId) continue;
    const labels = [...new Set(transaction.labels.map((label) => label.trim()).filter(Boolean))];
    for (const label of labels.length ? labels : [null]) {
      const row = groups.get(label) ?? { label, amount: 0, count: 0 };
      row.amount -= transaction.amount;
      row.count++;
      groups.set(label, row);
    }
  }
  return [...groups.values()].sort((a, b) => b.amount - a.amount || (a.label ?? "").localeCompare(b.label ?? ""));
}
