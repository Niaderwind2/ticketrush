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

    [Fact]
    public void La_somme_des_parts_est_egale_au_total()
    {
        Commandes.Sample((total, people) => Split.Among(total, people).Sum() == total);
    }

    [Fact]
    public void Deux_parts_ne_different_jamais_de_plus_d_un_centime()
    {
        Commandes.Sample((total, people) =>
        {
            var parts = Split.Among(total, people);
            return parts.Max() - parts.Min() <= 1;
        });
    }

    [Fact]
    public void Aucune_part_n_est_negative()
    {
        Commandes.Sample((total, people) => Split.Among(total, people).All(p => p >= 0));
    }
}
