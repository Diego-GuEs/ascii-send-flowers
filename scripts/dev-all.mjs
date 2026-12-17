import { spawn, spawnSync } from "node:child_process";
import { existsSync } from "node:fs";
import { resolve } from "node:path";
import { createInterface } from "node:readline";

const rootDir = resolve(import.meta.dirname, "..");
const frontendDir = resolve(rootDir, "frontend");
const viteBin = resolve(frontendDir, "node_modules/vite/bin/vite.js");

if (!existsSync(viteBin)) {
  console.error("No se encontró Vite. Ejecuta primero: npm --prefix frontend install");
  process.exit(1);
}

const children = [];
let shuttingDown = false;

function prefixLines(stream, label, colorCode, target) {
  const rl = createInterface({ input: stream });
  rl.on("line", (line) => {
    target.write(`\x1b[${colorCode}m[${label}]\x1b[0m ${line}\n`);
  });
}

function killTree(child) {
  if (!child.pid || child.exitCode !== null) return;
  if (process.platform === "win32") {
    spawnSync("taskkill", ["/pid", String(child.pid), "/T", "/F"], { stdio: "ignore" });
  } else {
    child.kill("SIGTERM");
  }
}

function shutdown(exitCode = 0) {
  if (shuttingDown) return;
  shuttingDown = true;
  for (const child of children) {
    killTree(child);
  }
  process.exit(exitCode);
}

function launch(label, colorCode, command, args, cwd) {
  const child = spawn(command, args, {
    cwd,
    stdio: ["ignore", "pipe", "pipe"],
  });

  prefixLines(child.stdout, label, colorCode, process.stdout);
  prefixLines(child.stderr, label, colorCode, process.stderr);

  child.on("error", (err) => {
    console.error(`[${label}] Error al iniciar: ${err.message}`);
    shutdown(1);
  });

  child.on("exit", (code) => {
    if (!shuttingDown) {
      shutdown(code ?? 0);
    }
  });

  children.push(child);
  return child;
}

process.on("SIGINT", () => shutdown(0));
process.on("SIGTERM", () => shutdown(0));

launch("api", "36", "dotnet", ["run", "--project", "backend/src/AsciiSendFlowers.Api"], rootDir);
launch("web", "35", process.execPath, [viteBin], frontendDir);
