"use client";

export const handleFileDownload = (blob: Blob, fileName: string): void => {
  // 1. Create a URL representing the blob object
  const url = window.URL.createObjectURL(blob);

  // 2. Create a temporary anchor element
  const link = document.createElement("a");
  link.href = url;
  link.setAttribute("download", fileName); // Sets the filename

  // 3. Append to body, click, and remove (required for some browsers like Firefox)
  document.body.appendChild(link);
  link.click();

  // 4. Clean up
  link.parentNode?.removeChild(link);
  window.URL.revokeObjectURL(url); // Free up memory
};
