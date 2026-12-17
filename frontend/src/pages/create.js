import "../styles/create.css";
import { encodeBouquet, LIMITS } from "../core/link-codec.js";
import { createShortBouquet } from "../core/api-client.js";

const form = document.getElementById("form");
const note = document.getElementById("note");
const count = document.getElementById("count");
const error = document.getElementById("error");
const result = document.getElementById("result");
const link = document.getElementById("link");
const copy = document.getElementById("copy");
const submitButton = form.querySelector('button[type="submit"]');

// los límites vienen del módulo: si cambian allá, cambian aquí
for (const [field, max] of Object.entries(LIMITS)) {
  form.elements[field].maxLength = max;
}

const updateCount = () => {
  count.textContent = `${note.value.length} / ${LIMITS.note}`;
};
note.addEventListener("input", updateCount);
updateCount();

form.elements.to.addEventListener("input", () => {
  error.hidden = true;
});

let copyTimer;

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  const data = Object.fromEntries(new FormData(form));

  if (!data.to.trim()) {
    error.hidden = false;
    form.elements.to.focus();
    return;
  }

  error.hidden = true;
  submitButton.disabled = true;

  let url;
  try {
    const created = await createShortBouquet(data, {
      apiBase: import.meta.env.VITE_API_URL ?? "",
    });
    url = created.shortUrl;
  } catch {
    // Respaldo sin backend: los datos viajan en la URL
    url = new URL(`flores.html?${encodeBouquet(data)}`, location.href).href;
  } finally {
    submitButton.disabled = false;
  }

  link.textContent = url;
  link.href = url;
  clearTimeout(copyTimer);
  copy.textContent = "Copiar";
  result.hidden = false;
});

copy.addEventListener("click", async () => {
  if (!link.href) return;
  clearTimeout(copyTimer);
  try {
    await navigator.clipboard.writeText(link.href);
    copy.textContent = "¡Copiado!";
  } catch {
    copy.textContent = "Error al copiar";
  }
  copyTimer = setTimeout(() => {
    copy.textContent = "Copiar";
  }, 2000);
});
