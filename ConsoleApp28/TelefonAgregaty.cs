using System;
using System.Linq;

public class TelefonAgregaty
{
    public static void VykonatyAgregaty(Telefon[] telefony, string vyrobnyk)
    {
        int kilkist = telefony.Count();

        int bilshe100 = telefony.Count(t => t.Tsina > 100);

        int diapazon400_700 =
            telefony.Count(t => t.Tsina >= 400 && t.Tsina <= 700);

        int poVyrobnyku =
            telefony.Count(t => t.Vyrobnyk == vyrobnyk);

        Telefon minTsina =
            telefony.OrderBy(t => t.Tsina).First();

        Telefon maxTsina =
            telefony.OrderByDescending(t => t.Tsina).First();

        Telefon najstarishyi =
            telefony.OrderBy(t => t.DataVypusku).First();

        Telefon najsvizhishyi =
            telefony.OrderByDescending(t => t.DataVypusku).First();

        decimal serednyaTsina =
            telefony.Average(t => t.Tsina);
    }
}