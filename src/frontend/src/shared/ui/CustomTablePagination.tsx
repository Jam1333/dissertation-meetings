"use client";

import TablePagination from "@mui/material/TablePagination";
import { PagedList } from "../model/list";
import { usePathname, useRouter, useSearchParams } from "next/navigation";
import { ChangeEvent } from "react";

interface CustomTablePaginationProps<T> {
  pagedList: PagedList<T>;
}

export function CustomTablePagination<T>({
  pagedList,
}: CustomTablePaginationProps<T>) {
  const router = useRouter();
  const pathname = usePathname();
  const searchParams = useSearchParams();

  const onPageChange = (
    event: React.MouseEvent<HTMLButtonElement, MouseEvent> | null,
    page: number
  ) => {
    event?.preventDefault();

    // Create a new URLSearchParams instance from the current searchParams
    const currentParams = new URLSearchParams(searchParams.toString());

    currentParams.set("page", (page + 1).toString());

    // Convert to string
    const queryString = currentParams.toString();

    // Construct the new URL and navigate
    router.push(`${pathname}?${queryString}`);
  };

  const onPageSizeChange = (
    event: ChangeEvent<HTMLInputElement | HTMLTextAreaElement>
  ) => {
    event?.preventDefault();

    // Create a new URLSearchParams instance from the current searchParams
    const currentParams = new URLSearchParams(searchParams.toString());

    currentParams.set("pageSize", event.target.value);

    // Convert to string
    const queryString = currentParams.toString();

    // Construct the new URL and navigate
    router.push(`${pathname}?${queryString}`);
  };

  return (
    <TablePagination
      rowsPerPageOptions={[5, 10, 15]}
      component="div"
      count={pagedList.totalCount}
      rowsPerPage={pagedList.pageSize}
      page={pagedList.page - 1}
      onPageChange={onPageChange}
      onRowsPerPageChange={onPageSizeChange}
    />
  );
}
