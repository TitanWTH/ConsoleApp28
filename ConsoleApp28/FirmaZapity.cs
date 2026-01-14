using System;
using System.Linq;

public class FirmaZapity
{
    public static void VykonatyZapity(Firma[] firmy)
    {
        var vsiFirmy = firmy;

        var foodFirmy = firmy.Where(f => f.Nazva.Contains("Food"));

        var marketynh = firmy.Where(f => f.ProfilBiznesu == "Marketing");

        var marketynhAboIT =
            firmy.Where(f => f.ProfilBiznesu == "Marketing" || f.ProfilBiznesu == "IT");

        var bilshe100 = firmy.Where(f => f.KilkistPracivnykiv > 100);

        var diapazon100_300 =
            firmy.Where(f => f.KilkistPracivnykiv >= 100 && f.KilkistPracivnykiv <= 300);

        var london = firmy.Where(f => f.Adresa.Contains("London"));

        var dyrektorWhite = firmy.Where(f => f.DyrektorPIB.Contains("White"));

        var starshe2Roky =
            firmy.Where(f => (DateTime.Now - f.DataZasnuvannya).TotalDays > 730);

        var rivno123Dni =
            firmy.Where(f => (DateTime.Now - f.DataZasnuvannya).TotalDays == 123);

        var blackWhite =
            firmy.Where(f => f.DyrektorPIB.Contains("Black") && f.Nazva.Contains("White"));
    }
}