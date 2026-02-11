export function getTimeForDisplay(time: Date | string): string {
  if (time) {
    const date = new Date(time);
    const h = date.getHours().toString().padStart(2, "0");
    const m = date.getMinutes().toString().padStart(2, "0");
    const s = date.getSeconds().toString().padStart(2, "0");

    return `${h}:${m}:${s}`;
  }

  return "";
}

export function getFormattedDateTime(date: Date | string): string {
  if (date) {
    const d = new Date(date);
    const day = d.getDate().toString().padStart(2, "0");
    const month = (d.getMonth() + 1).toString().padStart(2, "0");
    const year = d.getFullYear();
    const h = d.getHours().toString().padStart(2, "0");
    const m = d.getMinutes().toString().padStart(2, "0");
    const s = d.getSeconds().toString().padStart(2, "0");

    return `${day}/${month}/${year} ${h}:${m}:${s}`;
  }

  return "";
}
