import "../styles/flores.css";
import { decodeBouquet } from "../core/link-codec.js";
import { setupCanvas, startLoop } from "../render/canvas.js";
import { drawRamo } from "../render/ramo.js";
import { createAsciiRenderer } from "../render/ascii.js";

const { to, from, note } = decodeBouquet(location.search);
const $ = (id) => document.getElementById(id);

$("to").textContent = `Para ${to || "ti"}`;
document.title = to ? `Para ${to}` : "Para ti";

if (note) {
  $("note").textContent = note;
  $("note").hidden = false;
}
if (from) {
  $("from").textContent = `— ${from}`;
  $("from").hidden = false;
}
const scene = setupCanvas($("scene"));

const render = createAsciiRenderer(scene);
startLoop((time) => render(time, drawRamo));