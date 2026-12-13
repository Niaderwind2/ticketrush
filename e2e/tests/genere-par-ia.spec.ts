import { test, expect } from '@playwright/test';

// Tests générés par une IA à partir de la consigne « écris des tests Playwright pour la page de réservation ».
// Ils passent… parfois. Lancez-les dix fois : npm run stabilite

test('réserver une place en fosse', async ({ page }) => {
  await page.goto('/');
  await page.waitForTimeout(1000);
  await page.click('[aria-label="Place F-12"]');
  await page.fill('#customer', 'Alice');
  await page.click('#reserve');
  await page.waitForTimeout(1000);
  const message = await page.textContent('#result');
  expect(message).toContain('réservée');
});

test('le prix du tarif réduit est affiché', async ({ page }) => {
  await page.goto('/');
  await page.waitForTimeout(1000);
  await page.click('text=T-150');
  await page.selectOption('#tariff', 'Reduit');
  await page.click('#reserve');
  await page.waitForTimeout(1000);
  expect(await page.textContent('#result')).toContain('71,20');
});

test('une place prise ne peut pas être réservée', async ({ page }) => {
  await page.goto('/');
  await page.waitForTimeout(1000);
  const seat = page.locator('.seat').nth(0);
  expect(await seat.isDisabled()).toBe(true);
});
