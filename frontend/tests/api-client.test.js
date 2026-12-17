import { describe, it, expect } from "vitest";
import { createShortBouquet, fetchBouquetByCode, normalizeBaseUrl } from "../src/core/api-client.js";

describe("api-client", () => {
  it("normaliza barras finales de la URL base", () => {
    expect(normalizeBaseUrl("https://api.ejemplo.com///")).toBe("https://api.ejemplo.com");
    expect(normalizeBaseUrl("")).toBe("");
  });

  it("crea un ramo corto con POST /api/bouquets", async () => {
    let calledUrl = "";
    let calledMethod = "";
    const fakeFetch = async (url, init) => {
      calledUrl = url;
      calledMethod = init.method;
      return {
        ok: true,
        status: 201,
        json: async () => ({ code: "k9x2m7", shortUrl: "https://api.ejemplo.com/r/k9x2m7" }),
      };
    };

    const result = await createShortBouquet(
      { to: "Ana", from: "Diego", note: "Hola" },
      { apiBase: "https://api.ejemplo.com/", fetchImpl: fakeFetch }
    );

    expect(calledUrl).toBe("https://api.ejemplo.com/api/bouquets");
    expect(calledMethod).toBe("POST");
    expect(result.code).toBe("k9x2m7");
    expect(result.shortUrl).toBe("https://api.ejemplo.com/r/k9x2m7");
  });

  it("obtiene un ramo por código corto", async () => {
    const fakeFetch = async (url) => {
      expect(url).toBe("/api/bouquets/k9x2m7");
      return {
        ok: true,
        status: 200,
        json: async () => ({ to: "Ana", from: "Diego", note: "Hola" }),
      };
    };

    const bouquet = await fetchBouquetByCode("k9x2m7", { fetchImpl: fakeFetch });
    expect(bouquet).toEqual({ to: "Ana", from: "Diego", note: "Hola" });
  });

  it("devuelve null cuando el código no existe (404)", async () => {
    const fakeFetch = async () => ({ ok: false, status: 404 });
    expect(await fetchBouquetByCode("noexiste", { fetchImpl: fakeFetch })).toBeNull();
  });
});
