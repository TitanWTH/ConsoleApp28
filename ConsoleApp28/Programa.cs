class Programa
{
    static void Main()
    {
        Firma[] firmy = new Firma[0];
        Telefon[] telefony = new Telefon[0];

        FirmaZapity.VykonatyZapity(firmy);
        TelefonAgregaty.VykonatyAgregaty(telefony, "Samsung");
    }
}