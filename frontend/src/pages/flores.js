import "../styles/flores.css";
import { decodeBouquet } from "../core/link-codec.js";
import { setupCanvas, startLoop } from "../render/canvas.js";
import { drawRamo } from "../render/ramo.js";
import { createAsciiRenderer } from "../render/ascii.js";
import { createAmbient } from "../audio/ambient.js";

const { to, from, note } = decodeBouquet(location.search);
const $ = (id) => document.getElementById(id);

$("to").textContent = `Para ${to || "ti"}`;
$("gate-to").textContent = `Para ${to || "ti"}`;
document.title = to ? `Para ${to}` : "Para ti";

if (note) {
  $("note").textContent = note;
  $("note").hidden = false;
}
if (from) {
  $("from").textContent = `— ${from}`;
  $("from").hidden = false;
}

const scene = setupCanvas($("scene"));q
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
