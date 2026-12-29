/// <reference types="node" />
import assert from "node:assert/strict";
import { test } from "node:test";
import { currentPeriodStart, periodBoundary, validStartDay } from "../src/lib/period.ts";

test("starting day accepts only whole days from 1 to 31", () => {
  for (const day of [1, 15, 28, 31]) assert.equal(validStartDay(day), true);
  for (const day of [undefined, null, "15", 0, -1, 32, 1.5, NaN, Infinity]) {
    assert.equal(validStartDay(day), false);
  }
});

test("month boundaries use the chosen day at local midnight", () => {
  assert.deepEqual(periodBoundary(new Date(2026, 10, 10, 18), 25), new Date(2026, 10, 25));
  assert.deepEqual(periodBoundary(new Date(2026, 10, 25), 1), new Date(2026, 10, 1));
});

test("default period contains today before, on, and after the chosen day", () => {
  assert.deepEqual(currentPeriodStart(new Date(2026, 11, 2, 18), 25), new Date(2026, 10, 25));
  assert.deepEqual(currentPeriodStart(new Date(2026, 11, 25), 25), new Date(2026, 11, 25));
  assert.deepEqual(currentPeriodStart(new Date(2026, 11, 25, 18), 25), new Date(2026, 11, 25));
  assert.deepEqual(currentPeriodStart(new Date(2026, 11, 26), 25), new Date(2026, 11, 25));
  assert.deepEqual(currentPeriodStart(new Date(2026, 0, 2), 25), new Date(2025, 11, 25));
});

test("default period respects clamped boundaries in short months", () => {
  assert.deepEqual(currentPeriodStart(new Date(2026, 1, 27, 23, 59), 31), new Date(2026, 0, 31));
  assert.deepEqual(currentPeriodStart(new Date(2026, 1, 28), 31), new Date(2026, 1, 28));
  assert.deepEqual(currentPeriodStart(new Date(2026, 2, 1), 31), new Date(2026, 1, 28));
  assert.deepEqual(currentPeriodStart(new Date(2024, 1, 29), 31), new Date(2024, 1, 29));
});

test("default period starts this month for day one or an invalid saved day", () => {
  assert.deepEqual(currentPeriodStart(new Date(2026, 11, 1), 1), new Date(2026, 11, 1));
  assert.deepEqual(currentPeriodStart(new Date(2026, 11, 25), 99), new Date(2026, 11, 1));
});

test("short months clamp the day and subsequent boundaries recover it", () => {
  const january = new Date(2026, 0, 31);
  const february = periodBoundary(january, 31, 1);
  assert.deepEqual(february, new Date(2026, 1, 28));
  assert.deepEqual(periodBoundary(february, 31, 1), new Date(2026, 2, 31));
  assert.deepEqual(periodBoundary(february, 31, -1), january);
  assert.deepEqual(periodBoundary(new Date(2024, 1, 1), 31), new Date(2024, 1, 29));
  assert.deepEqual(periodBoundary(new Date(2026, 3, 1), 31), new Date(2026, 3, 30));
});

test("month navigation crosses years and invalid stored days fall back to the first", () => {
  assert.deepEqual(periodBoundary(new Date(2026, 11, 25), 25, 1), new Date(2027, 0, 25));
  assert.deepEqual(periodBoundary(new Date(2026, 0, 25), 25, -1), new Date(2025, 11, 25));
  assert.deepEqual(periodBoundary(new Date(2026, 10, 25), 99), new Date(2026, 10, 1));
});
