export interface PagedList<T> {
    page: number;
    pageSize: number;
    totalCount: number;
    totalPagesCount: number;
    items: T[];
    hasPreviousPage: boolean;
    hasNextPage: boolean;
}