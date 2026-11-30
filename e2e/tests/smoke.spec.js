const fs = require('fs');
const path = require('path');
const { test, expect } = require('@playwright/test');
const { PNG } = require('pngjs');

const SCREENSHOTS = path.join(__dirname, '..', 'screenshots');

/** Debug helper: prints a coarse ASCII thumbnail of a screenshot to the log. */
function asciiThumbnail(pngBuffer, cols = 80, rows = 24) {
  const png = PNG.sync.read(pngBuffer);
  const ramp = ' .:-=+*#%@';
  let out = '';
  for (let y = 0; y < rows; y++) {
    for (let x = 0; x < cols; x++) {
      const px = Math.floor((x + 0.5) * png.width / cols), py = Math.floor((y + 0.5) * png.height / rows);
      const i = (py * png.width + px) * 4;
      const l = (png.data[i] * 0.3 + png.data[i + 1] * 0.59 + png.data[i + 2] * 0.11) / 255;
      out += ramp[Math.min(ramp.length - 1, Math.floor(l * ramp.length))];
    }
    out += '\n';
  }
  const c = (png.data[0] + ',' + png.data[1] + ',' + png.data[2] + ',' + png.data[3]);
  return out + `first pixel rgba=${c}`;
}

/** Number of distinct (coarsely quantised) colours: a blank canvas has one or two. */
function distinctColours(pngBuffer) {
  const png = PNG.sync.read(pngBuffer);
  const colours = new Set();
  for (let i = 0; i < png.data.length; i += 4 * 7) {
    colours.add(`${png.data[i] >> 4},${png.data[i + 1] >> 4},${png.data[i + 2] >> 4}`);
  }
  return colours.size;
}

/** Resolves when the game logs "[IversTales] Scene ready: <scene>" (see SceneReadyLogger.cs). */
function sceneReady(page, scene) {
  return page.waitForEvent('console', {
    predicate: (message) => message.text().includes(`[IversTales] Scene ready: ${scene}`),
    timeout: 6 * 60 * 1000,
  });
}

test('the WebGL build boots, shows the main menu and starts level 1', async ({ page }) => {
  fs.mkdirSync(SCREENSHOTS, { recursive: true });

  // Keep a handle on the Unity instance created by the page template: wrap
  // createUnityInstance as soon as the loader script has run, before the
  // template's own onload handler calls it.
  await page.addInitScript(() => {
    document.addEventListener('load', (event) => {
      const src = event.target && event.target.src;
      if (!src || !src.includes('.loader.js') || typeof window.createUnityInstance !== 'function') return;
      const original = window.createUnityInstance;
      window.createUnityInstance = (...args) =>
        original(...args).then((instance) => (window.unityInstance = instance));
    }, true);
  });

  const errors = [];
  page.on('pageerror', (error) => errors.push(`pageerror: ${error.message}`));
  page.on('console', (message) => {
    if (process.env.E2E_VERBOSE) console.log(`[browser ${message.type()}] ${message.text()}`);
    if (message.type() === 'error' && !/favicon/i.test(message.text())) {
      errors.push(`console: ${message.text()}`);
    }
  });

  const menuReady = sceneReady(page, 'MainMenu');
  await page.goto('/index.html');
  await menuReady;

  const canvas = page.locator('#unity-canvas');
  await expect(canvas).toBeVisible();
  await page.waitForTimeout(5000);

  const menu = await canvas.screenshot({ path: path.join(SCREENSHOTS, 'main-menu.png') });
  expect(distinctColours(menu), 'main menu should not be a blank canvas').toBeGreaterThan(40);

  // Same call the Play button makes (MainMenuManager.Play on UI_MainMenu_Manager).
  await page.waitForFunction(() => !!window.unityInstance, null, { timeout: 30 * 1000 });
  const levelReady = sceneReady(page, 'Level1');
  await page.evaluate(() => window.unityInstance.SendMessage('UI_MainMenu_Manager', 'Play'));
  await levelReady;
  await page.waitForTimeout(8000);

  if (process.env.E2E_DEBUG) {
    console.log(asciiThumbnail(menu));
    const fps = await page.evaluate(() => new Promise((resolve) => {
      let n = 0; const t0 = performance.now();
      const tick = () => { n++; if (performance.now() - t0 < 20000) requestAnimationFrame(tick); else resolve(n / 20); };
      requestAnimationFrame(tick);
    }));
    console.log(`--- rAF frames per second in level 1: ${fps}`);
    for (let t = 0; t < 4; t++) {
      const t0 = Date.now();
      const shot = await canvas.screenshot();
      console.log(`--- level frame ${t} colours=${distinctColours(shot)} took ${Date.now() - t0} ms`);
      console.log(asciiThumbnail(shot));
    }
    console.log('ERRORS:\n' + errors.join('\n'));
  }

  const level = await canvas.screenshot({ path: path.join(SCREENSHOTS, 'level-1.png') });
  expect(distinctColours(level), 'level 1 should render').toBeGreaterThan(40);

  expect(errors, errors.join('\n')).toEqual([]);
});
