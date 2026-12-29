export { cn } from "cn";

export type WithElementRef<T> = T & {
  ref?: HTMLElement | null;
};
