using TicketRush.Domain;

namespace TicketRush.UnitTests;

/// <summary>
/// Tests écrits avec la fonctionnalité « Payer entre amis ». Ils passent tous.
/// </summary>
public class SplitTests
{
    [Fact]
    public void Un_total_rond_se_partage_en_parts_egales()
    {
        Assert.Equal([2000, 2000, 2000], Split.Among(6000, 3));
    }

    [Fact]
    public void Une_seule_personne_paie_tout()
    {
        Assert.Equal([8900], Split.Among(8900, 1));
    }

    [Fact]
    public void Deux_amis_se_partagent_une_place_en_fosse()
    {
        Assert.Equal([3250, 3250], Split.Among(6500, 2));
    }

    [Fact]
    public void Quatre_amis_se_partagent_quatre_places_en_categorie_2()
    {
        Assert.Equal([5050, 5050, 5050, 5050], Split.Among(4 * 4900 + 600, 4));
    }

    [Fact]
    public void On_ne_partage_pas_entre_zero_personne()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Split.Among(6000, 0));
    }

    [Fact]
    public void On_ne_partage_pas_entre_plus_de_vingt_personnes()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Split.Among(6000, 21));
    }
}
