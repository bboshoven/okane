export function validStartDay(day: unknown): day is number {
  return typeof day === "number" && Number.isInteger(day) && day >= 1 && day <= 31;
}

// Build each boundary from its intended day so February never shifts later months.
export function periodBoundary(month: Date, day: number, offset = 0): Date {
  const target = new Date(month.getFullYear(), month.getMonth() + offset, 1);
  const lastDay = new Date(target.getFullYear(), target.getMonth() + 1, 0).getDate();
  target.setDate(Math.min(validStartDay(day) ? day : 1, lastDay));
  return target;
}

export function currentPeriodStart(today: Date, day: number): Date {
  const start = periodBoundary(today, day);
  return today < start ? periodBoundary(today, day, -1) : start;
}
