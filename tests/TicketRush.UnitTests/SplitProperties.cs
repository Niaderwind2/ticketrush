using CsCheck;
using TicketRush.Domain;

namespace TicketRush.UnitTests;

/// <summary>
/// TP tests de propriétés. Un test d'exemple vérifie un cas choisi par quelqu'un.
/// Une propriété décrit ce qui doit être vrai pour TOUS les cas : CsCheck en génère des centaines,
/// et s'il trouve un contre-exemple, il le réduit au plus petit cas qui échoue.
/// </summary>
public class SplitProperties
{
    // Les données : un total entre 0 et 2 000 € (en centimes) et un nombre de personnes entre 1 et 20.
    private static readonly Gen<(int Total, int People)> Commandes =
        Gen.Select(Gen.Int[0, 200_000], Gen.Int[1, Split.MaxPeople]);

    [Fact]
    public void Il_y_a_une_part_par_personne()
    {
        Commandes.Sample((total, people) => Split.Among(total, people).Count == people);
    }

    // À vous : écrivez une propriété pour chaque règle métier écrite en haut de Split.cs.
}
