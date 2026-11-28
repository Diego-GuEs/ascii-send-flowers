import { describe, it, expect } from "vitest";
import { encodeBouquet, decodeBouquet } from "../src/core/link-codec.js";

describe("link-codec", () => {
  it("codifica y decodifica sin perder datos", () => {
    const data = { to: "Ana & Luis", from: "Diego", note: "¡Hola! 🌸" };
    expect(decodeBouquet(encodeBouquet(data))).toEqual(data);
  });

  it("omite campos vacíos para que el link sea corto", () => {
    expect(encodeBouquet({ to: "Ana", from: "", note: "" })).toBe("t=Ana");
  });

  it("limpia espacios y recorta al máximo permitido", () => {
    const { to } = decodeBouquet("t=" + "  Ana   María  " + "x".repeat(50));
    expect(to.length).toBe(40);
    expect(to.startsWith("Ana María")).toBe(true);
  });
});