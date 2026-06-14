import mime from "mime";

export const base64ToFileString = (base64: string, fileName: string) => {
  return `data:${mime.getType(fileName)};base64,${base64}`;
};
