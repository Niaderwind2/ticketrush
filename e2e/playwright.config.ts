import { defineConfig } from '@playwright/test';

// TicketRush doit tourner : docker compose up -d --build --wait
export default defineConfig({
  testDir: './tests',
  globalSetup: './global-setup.ts',
  timeout: 15_000,
  fullyParallel: true,
  retries: 0, // pas de nouvelle tentative : on veut VOIR les tests instables
  reporter: [['list'], ['html', { open: 'never' }]],
  use: {
    baseURL: process.env.BASE_URL ?? 'http://localhost:8080',
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
  },
});
