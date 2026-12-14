"use strict";

const canvas = document.getElementById("game");
const ctx = canvas.getContext("2d");
const intro = document.getElementById("intro");
const phone = document.getElementById("phone");
const hpEl = document.getElementById("hp");
const wantedEl = document.getElementById("wanted");
const missionEl = document.getElementById("mission");

let dpr = 1;
let width = 0;
let height = 0;
let hp = 500;
let wanted = 0;
let zoom = 1;
let started = false;
let phoneOpen = false;
const keys = new Set();
const player = { x: 0, y: 0, radius: 14, angle: 0 };

const missions = [
  "МИССИЯ 1: Доехать до района Порт",
  "МИССИЯ 2: Найти Алису возле отеля",
  "МИССИЯ 3: Оставить машину в гараже",
  "МИССИЯ 4: Встретить связного",
  "МИССИЯ 5: Сорвать сделку",
  "МИССИЯ 6: Уйти от преследования",
  "МИССИЯ 7: Вернуться в Сити",
  "МИССИЯ 8: Защитить район",
  "МИССИЯ 9: Финальная встреча",
  "МИССИЯ 10: Новая жизнь"
];
let missionIndex = 0;

function resize() {
  dpr = Math.min(window.devicePixelRatio || 1, 2);
  width = window.innerWidth;
  height = window.innerHeight;
  canvas.width = width * dpr;
  canvas.height = height * dpr;
  canvas.style.width = width + "px";
  canvas.style.height = height + "px";
  ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
}

function updateHud() {
  hpEl.textContent = hp;
  wantedEl.textContent = "★".repeat(wanted) + "☆".repeat(7 - wanted);
}

function showToast(text) {
  missionEl.textContent = text;
  missionEl.hidden = false;
  clearTimeout(showToast.timer);
  showToast.timer = setTimeout(() => missionEl.hidden = true, 2200);
}

function togglePhone() {
  phoneOpen = !phoneOpen;
  phone.hidden = !phoneOpen;
}

function roadRect(x, y, w, h) {
  ctx.fillStyle = "#303849";
  ctx.fillRect(x, y, w, h);
  ctx.fillStyle = "#c0c5a0";
  ctx.globalAlpha = .6;
  if (w > h) for (let i = x + 30; i < x + w; i += 70) ctx.fillRect(i, y + h / 2 - 2, 35, 4);
  else for (let i = y + 30; i < y + h; i += 70) ctx.fillRect(x + w / 2 - 2, i, 4, 35);
  ctx.globalAlpha = 1;
}

function building(x, y, w, h, color) {
  ctx.fillStyle = "rgba(0,0,0,.28)";
  ctx.fillRect(x + 10, y + 12, w, h);
  ctx.fillStyle = color;
  ctx.fillRect(x, y, w, h);
  ctx.fillStyle = "#9fbdcf";
  for (let yy = y + 18; yy < y + h - 10; yy += 28) {
    for (let xx = x + 16; xx < x + w - 10; xx += 30) ctx.fillRect(xx, yy, 14, 9);
  }
}

function drawWorld() {
  ctx.clearRect(0, 0, width, height);
  ctx.save();
  ctx.translate(width / 2 - player.x * zoom, height / 2 - player.y * zoom);
  ctx.scale(zoom, zoom);

  ctx.fillStyle = "#355a3b";
  ctx.fillRect(-1400, -1400, 2800, 2800);
  roadRect(-1400, -70, 2800, 140);
  roadRect(-70, -1400, 140, 2800);
  roadRect(-1400, 520, 2800, 120);
  roadRect(-700, -1400, 120, 2800);

  building(-1250, -560, 360, 300, "#59616d");
  building(-1250, 220, 360, 300, "#4e6475");
  building(-560, -1250, 300, 360, "#68644f");
  building(-560, 760, 300, 360, "#56586d");
  building(650, -1250, 360, 360, "#59616d");
  building(650, 220, 360, 300, "#6a5955");
  building(1120, -560, 260, 300, "#506273");
  building(300, 760, 260, 300, "#5b6452");

  ctx.fillStyle = "#ffcf43";
  ctx.beginPath();
  ctx.arc(900, -900, 18, 0, Math.PI * 2);
  ctx.fill();
  ctx.fillStyle = "#fff";
  ctx.font = "800 16px system-ui";
  ctx.fillText("МИССИЯ", 860, -930);

  ctx.fillStyle = "#316ed1";
  ctx.beginPath();
  ctx.arc(player.x, player.y, player.radius, 0, Math.PI * 2);
  ctx.fill();
  ctx.fillStyle = "#e8bc9a";
  ctx.beginPath();
  ctx.arc(player.x, player.y - 8, 7, 0, Math.PI * 2);
  ctx.fill();
  ctx.restore();
}

function update() {
  if (!started || phoneOpen) return;
  let dx = 0;
  let dy = 0;
  if (keys.has("ArrowLeft") || keys.has("a")) dx--;
  if (keys.has("ArrowRight") || keys.has("d")) dx++;
  if (keys.has("ArrowUp") || keys.has("w")) dy--;
  if (keys.has("ArrowDown") || keys.has("s")) dy++;
  if (dx || dy) {
    const length = Math.hypot(dx, dy);
    player.x = Math.max(-1320, Math.min(1320, player.x + dx / length * 3.4));
    player.y = Math.max(-1320, Math.min(1320, player.y + dy / length * 3.4));
    player.angle = Math.atan2(dy, dx);
  }

  const distanceToMission = Math.hypot(player.x - 900, player.y + 900);
  if (distanceToMission < 55) {
    missionIndex = (missionIndex + 1) % missions.length;
    player.x -= 100;
    showToast(missions[missionIndex]);
  }
}

function loop() {
  update();
  drawWorld();
  requestAnimationFrame(loop);
}

document.getElementById("start").addEventListener("click", () => {
  intro.hidden = true;
  started = true;
  showToast(missions[0]);
});

document.getElementById("phoneButton").addEventListener("click", togglePhone);
document.getElementById("closePhone").addEventListener("click", togglePhone);
document.getElementById("camera").addEventListener("click", () => {
  zoom = zoom === 1 ? .68 : 1;
  showToast(zoom === 1 ? "ВИД: ТРЕТЬЕ ЛИЦО" : "ВИД: ОБЗОР");
});
document.getElementById("wantedUp").addEventListener("click", () => {
  wanted = Math.min(7, wanted + 1);
  updateHud();
});
document.getElementById("damage").addEventListener("click", () => {
  hp = Math.max(0, hp - 50);
  if (hp === 0) hp = 500;
  updateHud();
});
document.querySelectorAll("[data-phone]").forEach(button => {
  button.addEventListener("click", () => showToast(button.dataset.phone + ": раздел игры в разработке"));
});

window.addEventListener("keydown", event => keys.add(event.key));
window.addEventListener("keyup", event => keys.delete(event.key));
document.querySelectorAll("[data-key]").forEach(button => {
  const key = button.dataset.key;
  button.addEventListener("pointerdown", event => { event.preventDefault(); keys.add(key); });
  button.addEventListener("pointerup", event => { event.preventDefault(); keys.delete(key); });
  button.addEventListener("pointercancel", () => keys.delete(key));
  button.addEventListener("pointerleave", () => keys.delete(key));
});

window.addEventListener("resize", resize);
resize();
updateHud();
loop();
