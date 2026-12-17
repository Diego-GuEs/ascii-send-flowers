import "../styles/flores.css";
import { decodeBouquet } from "../core/link-codec.js";
import { fetchBouquetByCode } from "../core/api-client.js";
import { setupCanvas, startLoop } from "../render/canvas.js";
import { drawRamo } from "../render/ramo.js";
import { createAsciiRenderer } from "../render/ascii.js";
import { createAmbient } from "../audio/ambient.js";

const $ = (id) => document.getElementById(id);

function renderDedication({ to, from, note }) {
  $("to").textContent = `Para ${to || "ti"}`;
  $("gate-to").textContent = `Para ${to || "ti"}`;
  document.title = to ? `Para ${to}` : "Para ti";

  if (note) {
    $("note").textContent = note;
    $("note").hidden = false;
  } else {
    $("note").hidden = true;
  }

  if (from) {
    $("from").textContent = `— ${from}`;
    $("from").hidden = false;
  } else {
    $("from").hidden = true;
  }
}

const params = new URLSearchParams(location.search);
const code = params.get("c");

renderDedication(decodeBouquet(location.search));

if (code) {
  fetchBouquetByCode(code, { apiBase: import.meta.env.VITE_API_URL ?? "" })
    .then((bouquet) => {
      if (bouquet) renderDedication(bouquet);
    })
    .catch(() => {
      // Si falla la red, mantiene los datos de respaldo si existían
    });
}

const scene = setupCanvas($("scene"));
const render = createAsciiRenderer(scene);
const ambient = createAmbient();

// todo arranca con el clic: el navegador solo permite audio después de un gesto
$("gate").addEventListener(
  "click",
  () => {
    $("gate").classList.add("gate-hide");
    document.querySelector("main").classList.add("main-show");
    ambient.start();
    $("mute").hidden = false;
    startLoop((time) => render(time, drawRamo));
  },
  { once: true }
);

$("mute").addEventListener("click", () => {
  $("mute").textContent = ambient.toggle() ? "🔇" : "♪";
});
