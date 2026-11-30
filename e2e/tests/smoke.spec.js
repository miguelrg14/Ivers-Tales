const fs = require('fs');
const path = require('path');
const { test, expect } = require('@playwright/test');
const { PNG } = require('pngjs');

const SCREENSHOTS = path.join(__dirname, '..', 'screenshots');

/** Number of distinct (coarsely quantised) colours: a blank canvas has one or two. */
function distinctColours(pngBuffer) {
  const png = PNG.sync.read(pngBuffer);
  const colours = new Set();
  for (let i = 0; i < png.data.length; i += 4 * 7) {
    colours.add(`${png.data[i] >> 4},${png.data[i + 1] >> 4},${png.data[i + 2] >> 4}`);
  }
  return colours.size;
}

/** Share of (sampled) pixels that are practically black. */
function blackShare(pngBuffer) {
  const png = PNG.sync.read(pngBuffer);
  let black = 0, total = 0;
  for (let i = 0; i < png.data.length; i += 4 * 7) {
    total++;
    if (png.data[i] < 12 && png.data[i + 1] < 12 && png.data[i + 2] < 12) black++;
  }
  return black / total;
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

  // graphics=low (BrowserBuildAdjustments.cs) halves the render scale and turns
  // shadows off: the runner has no GPU and renders WebGL in software.
  const menuReady = sceneReady(page, 'MainMenu');
  await page.goto('/index.html?graphics=low');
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

  // Software rendering draws the 3D level at a few frames per second at best, so
  // keep taking screenshots until a rendered frame shows up.
  let levelColours = 0;
  let levelBlack = 1;
  const deadline = Date.now() + 5 * 60 * 1000;
  while (Date.now() < deadline) {
    await page.waitForTimeout(5000);
    const level = await canvas.screenshot({ path: path.join(SCREENSHOTS, 'level-1.png'), timeout: 3 * 60 * 1000 });
    levelColours = distinctColours(level);
    levelBlack = blackShare(level);
    if (levelColours > 40 && levelBlack < 0.97) break;
  }
  expect(levelColours, 'level 1 should render').toBeGreaterThan(40);
  // Regression: the fade-from-black used to freeze when the intro screen paused the game.
  expect(levelBlack, 'level 1 should not be (almost) a black screen').toBeLessThan(0.97);

  expect(errors, errors.join('\n')).toEqual([]);
});
