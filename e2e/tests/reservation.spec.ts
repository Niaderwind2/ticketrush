import { test, expect } from '@playwright/test';

// Un test écrit pour être stable :
// - il maîtrise ses données : la base est remise à zéro avant le lancement (global-setup.ts),
//   et chaque exécution prend SA place, pour ne pas entrer en concurrence avec les tests qui tournent en parallèle ;
// - il cherche les éléments comme un utilisateur : par leur rôle et leur texte, pas par leur id CSS ;
// - il n'attend jamais un nombre fixe de millisecondes : expect(...) réessaie jusqu'à ce que la page soit prête.

test('un fan réserve une place libre en catégorie 2 et voit son prix', async ({ page }, testInfo) => {
  const label = `T-${151 + testInfo.repeatEachIndex}`;
  await page.goto('/');

  await page.getByRole('button', { name: `Place ${label}`, exact: true }).click();
  await page.getByLabel('Votre nom').fill(`Fan ${label}`); // un client par place : le quota limite à 6 billets par personne
  await page.getByRole('button', { name: 'Réserver' }).click();

  await expect(page.getByRole('status')).toHaveText(`Place ${label} réservée pour 49,00 €. Vous avez 10 minutes pour payer.`);
  await expect(page.getByRole('button', { name: `Place ${label}`, exact: true })).toBeDisabled();
});
