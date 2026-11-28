export const LIMITS = Object.freeze({ to: 40, from: 40, note: 140 });
const KEYS = { to: "t", from: "f", note: "n" };

export const clean = (value, max) =>
  String(value ?? "")
    .replace(/[\u0000-\u001f\u007f]/g, "") // quita caracteres de control
    .replace(/\s+/g, " ")
    .trim()
    .slice(0, max);

export function encodeBouquet(data) {
  const params = new URLSearchParams();
  for (const [field, key] of Object.entries(KEYS)) {
    const value = clean(data[field], LIMITS[field]);
    if (value) params.set(key, value);
  }
  return params.toString();
}

export function decodeBouquet(query) {
  const params = new URLSearchParams(query);
  return Object.fromEntries(
    Object.entries(KEYS).map(([field, key]) => [field, clean(params.get(key), LIMITS[field])])
  );
}