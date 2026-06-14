"use client";

import { usePathname, useSearchParams } from "next/navigation";

export const useDynamicSearchParams = () => {
  const pathname = usePathname();
  const searchParams = useSearchParams();

  const deleteListSearchParams = (currentParams: URLSearchParams) => {
    currentParams.delete("page");
    currentParams.delete("pageSize");
    currentParams.delete("searchTerm");
    currentParams.delete("ignoreIrrelevant");
  };

  const setSearchParam = (key: string, value: string) => {
    const currentParams = new URLSearchParams(searchParams);

    currentParams.set(key, value);

    deleteListSearchParams(currentParams);

    window.location.href = `${pathname}?${currentParams.toString()}`;
  };

  const deleteSearchParam = (key: string) => {
    const currentParams = new URLSearchParams(searchParams);

    currentParams.delete(key);

    deleteListSearchParams(currentParams);

    window.location.href = `${pathname}?${currentParams.toString()}`;
  };

  return {
    setSearchParam,
    deleteSearchParam,
  };
};
