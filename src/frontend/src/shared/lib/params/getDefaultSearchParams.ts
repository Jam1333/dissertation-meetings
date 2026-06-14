export const getDefaultSearchParams = (searchParams: {
  [key: string]: string | string[] | undefined;
}) => {
  const page = parseInt(searchParams["page"] as string, 10) || 1;
  const pageSize = parseInt(searchParams["pageSize"] as string, 10) || 10;
  const searchTerm = searchParams["searchTerm"] as string | undefined;
  const ignoreIrrelevant = searchParams["ignoreIrrelevant"] === "true";

  return {
    page: page,
    pageSize: pageSize,
    searchTerm: searchTerm,
    ignoreIrrelevant: ignoreIrrelevant,
  };
};
