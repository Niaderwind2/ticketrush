namespace TicketRush.Domain;

/// <summary>
/// Nouvelle fonctionnalité : « Payer entre amis ».
/// Un client réserve plusieurs places et partage le montant de la commande entre ses amis.
/// Chacun reçoit un lien de paiement pour sa part.
///
/// Règles métier :
/// - la somme des parts est exactement égale au total (pas un centime de plus, pas un de moins) ;
/// - les parts sont aussi égales que possible : deux parts ne diffèrent jamais de plus d'un centime ;
/// - on peut partager entre 1 et 20 personnes.
/// </summary>
public static class Split
{
    public const int MaxPeople = 20;

    public static IReadOnlyList<int> Among(int totalCents, int people)
    {
        if (totalCents < 0)
            throw new ArgumentOutOfRangeException(nameof(totalCents), "Le total ne peut pas être négatif");
        if (people is < 1 or > MaxPeople)
            throw new ArgumentOutOfRangeException(nameof(people), $"On partage entre 1 et {MaxPeople} personnes");

        // Chacun paie la part entière ; les centimes qui restent vont, un par un, aux premières personnes.
        var share = totalCents / people;
        var remainder = totalCents % people;
        return Enumerable.Range(0, people).Select(i => i < remainder ? share + 1 : share).ToList();
    }
}
