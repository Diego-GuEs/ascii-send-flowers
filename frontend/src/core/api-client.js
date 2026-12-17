export const normalizeBaseUrl = (base = "") => String(base || "").trim().replace(/\/+$/, "");

export async function createShortBouquet(data, { apiBase = "", fetchImpl = fetch } = {}) {
  const base = normalizeBaseUrl(apiBase);
  const response = await fetchImpl(`${base}/api/bouquets`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      to: data.to ?? "",
      from: data.from ?? "",
      note: data.note ?? "",
    }),
  });

  if (!response.ok) {
    throw new Error(`HTTP ${response.status}`);
  }

  return response.json();
}

export async function fetchBouquetByCode(code, { apiBase = "", fetchImpl = fetch } = {}) {
  const cleanCode = String(code ?? "").trim();
  if (!cleanCode) return null;

  const base = normalizeBaseUrl(apiBase);
  const response = await fetchImpl(`${base}/api/bouquets/${encodeURIComponent(cleanCode)}`);

  if (response.status === 404) return null;
  if (!response.ok) {
    throw new Error(`HTTP ${response.status}`);
  }

  return response.json();
}
