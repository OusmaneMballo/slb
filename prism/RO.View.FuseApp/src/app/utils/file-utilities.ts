export function displayFileSize(size: number): string {
  const i = size === 0 ? 0 : Math.floor(Math.log(size) / Math.log(1024));
  return `${<any>Math.round(size / Math.pow(1024, i)).toFixed(0) * 1} ${
    ['B', 'kB', 'MB', 'GB', 'TB'][i]
  }`;
}

export function downloadPackage(url: string) {
  const anchor = document.createElement('a');
  if (anchor.download !== undefined) {
    const blob: Blob = new Blob([], {
      type: 'Application/octet-stream',
    });
    const fileUrl = window.URL.createObjectURL(blob);

    anchor.setAttribute('href', url);
    anchor.setAttribute('download', `${url}`);
    anchor.click();
    window.URL.revokeObjectURL(fileUrl);
  }
}
