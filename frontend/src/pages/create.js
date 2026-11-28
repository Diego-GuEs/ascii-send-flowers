import { encodeBouquet, LIMITS } from "../core/link-codec.js";

const form = document.getElementById("form");
const note = document.getElementById("note");
const count = document.getElementById("count");
const error = document.getElementById("error");
const result = document.getElementById("result");
const link = document.getElementById("link");

// los límites vienen del módulo: si cambian allá, cambian aquí
for (const [field, max] of Object.entries(LIMITS)) {
  form.elements[field].maxLength = max;
}

const updateCount = () => {
  count.textContent = `${note.value.length} / ${LIMITS.note}`;
};
note.addEventListener("input", updateCount);
updateCount();

form.addEventListener("submit", (event) => {
  event.preventDefault();
  const data = Object.fromEntries(new FormData(form));

  if (!data.to.trim()) {
    error.hidden = false;
    form.elements.to.focus();
    return;
  }

  error.hidden = true;
  const url = `${location.origin}/bouquet.html?${encodeBouquet(data)}`;
  link.textContent = url;
  link.href = url;
  result.hidden = false;
});