// Les tests consommateur et fournisseur partagent le fichier de contrat : on les lance l'un après l'autre.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace TicketRush.ContractTests
{
    internal static class PactSettings
    {
        // Pact envoie par défaut des statistiques d'usage anonymes : on les coupe.
        [System.Runtime.CompilerServices.ModuleInitializer]
        internal static void DisableTelemetry() => Environment.SetEnvironmentVariable("PACT_DO_NOT_TRACK", "true");
    }
}
