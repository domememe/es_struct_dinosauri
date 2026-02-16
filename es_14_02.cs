using System;
using static System.Console;
enum Tipodinosauro
{
    Brontosauro,
    Triceratopo,
    Pterodattilo,
    TRex,
    Stegosauro
}
enum Taglia
{
    Piccolo,
    Medio,
    Grande
}
struct Dinosauro
{
    public Tipodinosauro[] tipo;
    public Taglia[] taglia;
    public int[] codice;
    public int[] forza;
    public string proprietario;
    public int[] età;
    public bool b;
    public int i, codicedascambiare, età2, forza2, taglia2, tipo2;
    public Dinosauro(Tipodinosauro[] dinosauro, Taglia[] dimensione, int[] Codice, int[] Forza, string Proprietario, int[] Età)
    {
        this.tipo = dinosauro;
        this.taglia = dimensione;
        this.codice = Codice;
        this.forza = Forza;
        this.proprietario = Proprietario;
        this.età = Età;
    }
    public void fine()
    {
        WriteLine("Yabadabadu!!!!!");
    }
    public void Sostituisci()
    {
        WriteLine("Come ti chiami?");
        ReadLine();
        do
        {
            WriteLine("Che dinosauro vuoi?");
            b = int.TryParse(ReadLine(), out i);
        } while(!b || i > 10 || i < 1);
        do
        {
            WriteLine("Dimmi il codice identificativo del tuo dinosauro");
            b = int.TryParse(ReadLine(), out codicedascambiare);
        } while (!b );
        do
        {
            WriteLine("Quanti anni ha?");
            b = int.TryParse(ReadLine(), out età2);
        } while (!b || età2 < 0 || età2 > 100);
        do
        {
            WriteLine("Quanto è forte?");
            b = int.TryParse(ReadLine(), out forza2);
        } while (!b || forza2 < 0 || forza2 > 100);
        do
        {
            WriteLine("Di che taglia è il dinosauro?(1 = piccolo , 2 = medio , 3 = grande)");
            b = int.TryParse(ReadLine(), out taglia2);
        } while (!b || taglia2 < 1 || taglia2 > 3);
        do
        {
            WriteLine("Di che tipo è il dinosauro(1=Brontosauro,2=Triceratopo, 3=Pterodattilo, 4=TRex, 5=Stegosauro");
            b = int.TryParse(ReadLine(), out tipo2);
        } while (!b || tipo2 < 1 || tipo2 > 5);
        codice[i] = codicedascambiare;
        forza[i] = forza2;
        età[i] = età2;
        tipo[i] = (Tipodinosauro)tipo2 - 1;
        taglia[i] = (Taglia)taglia2 - 1;
        WriteLine("Scambio dei dinosauri eseguito");
    }

    public void Stampa()
    {
        for (int i = 0; i < tipo.Length; i++)
        {
            WriteLine(i + " - Tipo : " + tipo[i] + " ,Taglia : " + taglia[i] + " ,Età : " + età[i] + " ,Forza " + forza[i]);
        }
    }
    public void Sostituisciproprietario()
    {
        WriteLine("Come ti chiami?");
        proprietario = ReadLine();
        WriteLine("Scambio dei proprietari eseguito");
    }
}

namespace es_struct_dinosauri2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool b;
            int scelta;
            int[] Codice = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Tipodinosauro[] dinosauro = new Tipodinosauro[10];
            Taglia[] dimensione = new Taglia[10];
            Random rnd = new Random();
            int[] Forza = new int[10], Età = new int[10];
            string Proprietario = "fred";
            int rnd1, rnd2;
            for (int i = 0; i < dinosauro.Length ; i++)
            {
                rnd1 = rnd.Next(0, 5);
                rnd2 = rnd.Next(0, 3);
                dinosauro[i] = (Tipodinosauro)rnd1 ;
                dimensione[i] = (Taglia)rnd2;
                rnd1 = rnd.Next(1, 100);
                rnd2 = rnd.Next(1, 101);
                Forza[i] = rnd1; Età[i] = rnd2;
            }
            Dinosauro d = new Dinosauro(dinosauro, dimensione, Codice, Forza, "Fred", Età);
            WriteLine("Ciao, sono "+ Proprietario+" e questi sono i miei dinosauri:");
            for (int i = 0; i < dinosauro.Length; i++)
            {
                WriteLine(i + " - Tipo : " + dinosauro[i] + " ,Taglia : " + dimensione[i] + " ,Età : " + Età[i] + " ,Forza " + Forza[i]);
            }
            do
            {
                do
                {
                    WriteLine("Menu :");
                    WriteLine("1 - Riempi il recinto");
                    WriteLine("2 - Sostituisci un dinosauro");
                    WriteLine("3 - Scambia proprietari");
                    WriteLine("4 - Esci");
                    b = int.TryParse(ReadLine(), out scelta);
                } while (!b || scelta < 1 || scelta > 4);

                switch (scelta)
                {
                    case 1:
                        d.Stampa();
                        break;

                    case 2:
                        d.Sostituisci();
                        break;

                    case 3:
                        d.Sostituisciproprietario();
                        break;

                    case 4:
                        d.fine();
                        break;
                }

            } while (scelta != 4);
        }
    }
}