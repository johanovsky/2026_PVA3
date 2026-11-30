using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20261102_Vyhledavani
{
    internal class Program
    {
        static int pocetPokusu = 0;

        /* naivni vyhledavani - funkce */
        public static bool Naivni(int[] pole, int hledany)
        {
            //predpokladam ze nenajdu
            bool nalezeno = false;
            //projdu CELE pole
            for(int i = 0; i < pole.Length; i++)
            {
                //kazdeho prvku se zeptam jestli se nerovna hledanemu
                if (pole[i] == hledany)
                {
                    //nasel jsem
                    nalezeno = true;
                }
            }
            //koncim a vratim vysledek
            return nalezeno;
        }

        /* vyhledavani bez zarazky - funkce */
        public static bool bezZarazky(int[] pole, int hledany)
        {
            //vynulujeme pocet pokusu
            pocetPokusu = 0;
            bool nalezeno = false;
            int i = 0;
            //dokud nenajdes
            //a soucasne
            //dokud jsi nevyjel z pole
            while((nalezeno == false) && (i < pole.Length))
            {
                //tak hledej
                if (pole[i] == hledany)
                {
                    //nalezeno
                    nalezeno = true;
                }
                //jedeme na dalsi
                i++;
                //zvysime pocet pokusu
                pocetPokusu++;
            }
            return nalezeno;
        }

        /* vyhledavani se zarazkou */
        public static bool seZarazkou(int[] pole, int hledany)
        {
            //vynulujeme pocet pokusu
            pocetPokusu = 0;
            bool nalezeno = false;
            int i = 0;
            
            // Priprava na hledani
            //nejprve vytvorime nove pole o jeden prvek delsi
            int[] novePole = new int[pole.Length + 1];
            //stare pole prekopiruju do noveho
            for(i = 0; i < pole.Length; i++)
            {
                novePole[i] = pole[i];
            }
            //pridani zarazky na konec noveho pole
            novePole[pole.Length] = hledany;

            //hledani
            //reset i
            i = 0;
            //staci jedna podminka v cyklu
            while(nalezeno == false)
            {
                //tak hledej v novem poli
                if (novePole[i] == hledany)
                {
                    //nalezeno
                    nalezeno = true;
                }
                //jdeme na dalsi prvek
                i++;
                //zvysime pocet pokus
                pocetPokusu++;
            }
            //jeste jeden test navic
            pocetPokusu++;
            //protoze urcite najdu, tak musim zjistit kde jsem nasel
            if (i == novePole.Length)
            {
                //nasel jsem az tu zarazku -> v puvodnim poli nebyl
                return false;
            } else
            {
                //nasel jsem driv nez na zarazce -> v puvodnim poli byl
                return true;
            }
        }

        /* binarni vyhledavani */
        public static bool binarni(int[] pole, int hledany)
        {
            //vynulujeme pocet pokusu
            pocetPokusu = 0;
            //meze -> prvotni nastaveni
            //leva mez je nulty prvek v poli
            int left = 0;
            //prava mez je posledni prvek v poli
            int right = pole.Length - 1;

            //opakuj dokud se meze neprekrizi
            do
            {
                //zvysime pocet pokusu
                pocetPokusu++;
                //spocitej stred
                int stred = (left + right) / 2;
                //kontrola stredu
                if (pole[stred] == hledany)
                {
                    //nalezeno
                    return true;
                }
                else if (pole[stred] < hledany)
                {
                    //to co hledam je vetsi nez stred -> posunu levou mez
                    left = stred + 1;
                } 
                else
                {
                    //to co hledam je mensi nez stred -> posunu pravou mez
                    right = stred - 1;
                }
            } while (left <= right);
            //kdyz se to dostane az se, tak jsem nenasel
            return false;
        }

        static void Main(string[] args)
        {
            /* zde vytvorime pole */
            int[] pole = new int[1000];

            /* nah. generator */
            Random rd = new Random();

            /* projdeme pole, naplnime hodnotama, vypiseme */
            for(int i = 0; i < pole.Length; i++)
            {
                /* nah. hodnota */
                pole[i] = rd.Next(pole.Length);
                /* vypis */
                Console.Write(pole[i] + ", ");
            }
            //odentrujeme vypis
            Console.WriteLine();

            //Testujeme vyhledavani
            int hledany = 5;
            //test naivniho vyhledavani
            if(Naivni(pole, hledany) == true)
            {
                Console.WriteLine("Cislo: " + hledany + " NALEZENO");
            } else
            {
                Console.WriteLine("Cislo: " + hledany + " NENALEZENO");
            }
            //test vyhledavani bez zarazky
            if (bezZarazky(pole, hledany) == true)
            {
                Console.WriteLine("Cislo: " + hledany + " NALEZENO");
            }
            else
            {
                Console.WriteLine("Cislo: " + hledany + " NENALEZENO");
            }
            //vypiseme pocet pokusu
            Console.WriteLine("Bez zarazky, pocet pokusu: " + pocetPokusu);
            //test vzhledavani se zarazkou
            if(seZarazkou(pole, hledany) == true)
            {
                Console.WriteLine("Cislo: " + hledany + " NALEZENO");
            } 
            else
            {
                Console.WriteLine("Cislo: " + hledany + " NENALEZENO");
            }
            //vypiseme pocet pokusu
            Console.WriteLine("Se zarazkou, pocet pokusu: " + pocetPokusu);
            //seradime pole ve kterem vyhledavame
            Array.Sort(pole);
            //vypis serazeneho pole foreach
            foreach(int cislo in pole)
            {
                Console.Write(cislo + ", ");
            }
            Console.WriteLine();
            //vypis serazeneho
            /*
            for (int i = 0; i < pole.Length; i++)
            {
                Console.Write(pole[i] + ", ");
            }
            Console.WriteLine();
            */
            //test binarniho vyhledavani
            if (binarni(pole, hledany) == true)
            {
                Console.WriteLine("Cislo: " + hledany + " NALEZENO");
            }
            else
            {
                Console.WriteLine("Cislo: " + hledany + " NENALEZENO");
            }
            //vypiseme pocet pokusu
            Console.WriteLine("Binarni, pocet pokusu: " + pocetPokusu);
        }
    }
}
