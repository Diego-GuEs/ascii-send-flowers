import { decodeBouquet } from "../core/link-codec.js";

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