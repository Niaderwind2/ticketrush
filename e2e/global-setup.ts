// Avant chaque lancement : on remet toutes les places en vente.
// Un test de bout en bout doit maîtriser ses données, sinon il dépend de ce que les runs précédents ont laissé.
export default async function globalSetup() {
  const baseURL = process.env.BASE_URL ?? 'http://localhost:8080';
  const response = await fetch(`${baseURL}/admin/reset`, { method: 'POST' });
  if (!response.ok) throw new Error(`TicketRush ne répond pas sur ${baseURL} : lancez docker compose up -d --build --wait`);
}
