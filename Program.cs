/*
Points clés de l'implémentation :
- Factorielle(int n) : Utilise la récursivité(n! = n * (n-1)!)
- EstPremier(int n) : Vérifie la divisibilité de 2 jusqu'à racine(n)
- PGCD(int a, int b) : Applique l'algorithme d'Euclide(PGCD(a, b) = PGCD(b, a mod b)))
- Fibonacci(int n) : chq terme est la somme des termes qui le précèdent
- Menu: 1e boucle while avec switch pr tester les méthodes en continu 
*/
using System;  // ça forunit les classes de base : Console, Math, ArgumentException
using System.Numerics; // ça fournit BigInteger pr les très grds entiers
using System.Collections.Generic; // forunit List<T> pr les collections génériques
using System.Text; // Fournit Encoding pr la configuration de l'encodage


namespace MathsUtilsLib  // 1 espace de noms pr regrouper les classes
{
    class MathsUtils  // Classe contenant toutes les méthodes mathématiques
    {
        // 1 . Factorielle(int n)
        public static BigInteger Factorielle(int n)
        {
            if(n < 0)
            {
                throw new ArgumentException("n doit être >= 0");
            }
            // Cas de base pr la récursivité
            if( n == 0 || n == 1) return 1;

            // On applique ça aux autres entiers
            return n * Factorielle(n-1);
        }

        // EstPremier(int n)
        public static bool EstPremier(int n)
        {
            if(n < 2) return false; // tout entier < à 2 n'est pas 1er
            if( n == 2) return true;  // 2 est le seul nombre 1er pair
            // Eliminons tous les autres nombres pairs
            if( n % 2 == 0) return false;

            // Test à partir de 3 en ne prenant que les nombres impairs
            for(int i = 3; i <= Math.Sqrt(n); i += 2) 
            {
                if(n % i == 0) return false;  // si i divise n alors n est 1er
            }
            // On n'a trouvé auucun d'autre diviseur à part lui meme, dc c'est 1er
            return true;
        }

        // PGCD(int a, int b) : Algo d'Euclide
        public static int PGCD(int a, int b)
        {
            // Gérons les cas négatifs aussi
            a = Math.Abs(a);
            b = Math.Abs(b);

            while( b!= 0) // Tant que b est non nul, on répète
            {
                int reste = a % b; // Le reste de la division euclidienne de a par b
                a = b; // a prend la valeur de b pr l'itération suivante
                b = reste; // b prend le reste   
            }
            return a;  // qd b s'annule, le PGCD se trouve ds a
        }

        public static List<BigInteger> Fibonacci(int n) // retourne 1e liste de n  1ers
        { 
            if(n <= 0)  // vérifie que le nbre de termes est valide
            
                return new List<BigInteger>();  // retourne 1e liste vide si n<= 0
            
            var suite = new List<BigInteger>{0, 1}; // Initialise la suite avec les 2 premiers termes: F(0) = 0, F(1) = 1
            for(int i = 2; i < n; i++)  // Calcul des termes svts à partir de l'indice 2
            {
                suite.Add(suite[i-1] + suite[i-2]);  // chq terme = somme des 2 précédents
            } 
            return suite.GetRange(0, Math.Min(n, suite.Count));    // retourne exactement n termes
        }

    }
    class Program  // Classe principale(ça contient le pt d'entrée)
    {
        static void Main(String[] args) // Pt d'entrée de l'application
        {
            Console.OutputEncoding = Encoding.UTF8; // On configure la sortie console en UTF8(accents, caractères spéciaux)
            Console.InputEncoding = Encoding.UTF8;  // On configure la saisie console en UTF8
            
            bool continuer = true;  // variable qui va controler la boucle principale
            while (continuer)  // boucle principale: tourne jusqu'à ce que l'udtilisateur quite
            {
                Console.Clear(); // Efface le contenu de la console à chq itération

                // Affichons le menu avec la boite Unicode
                Console.WriteLine("╔══════════════════════════════════╗");
                Console.WriteLine("║    Bibliothèque Mathématique      ║");
                Console.WriteLine("╠══════════════════════════════════╣");
                Console.WriteLine("║  1. Factorielle                   ║");
                Console.WriteLine("║  2. Nombre premier                ║");
                Console.WriteLine("║  3. PGCD                          ║");
                Console.WriteLine("║  4. Suite de Fibonacci            ║");
                Console.WriteLine("║  0. Quitter                       ║");
                Console.WriteLine("╚══════════════════════════════════╝");

                Console.Write("\nVotre choix : ");
                string choix = Console.ReadLine();
                Console.WriteLine();

                switch(choix)
                {
                    case "1" :  // L'utilisateur  a choisi la factorielle
                    Console.Write("\nEntrez n : ");
                    if(int.TryParse(Console.ReadLine(), out int fn) && fn >= 0)  // On convertit la saisie en entier
                        {
                            Console.WriteLine($"{fn}! = {MathsUtils.Factorielle(fn)}");
                        }
                    else
                        {
                            Console.WriteLine("Entrée invalide. n doit être un entier >= 0");
                        }
                    break;

                    case "2":                        // L'utilisateur a choisi la vérification de nombre premier
                    Console.Write("Entrez n : ");
                    if (int.TryParse(Console.ReadLine(), out int pn))            // Tente de convertir la saisie en entier
                        Console.WriteLine($"{pn} est {(MathsUtils.EstPremier(pn) ? "PREMIER" : "composé")}."); // Affiche PREMIER ou composé
                    else
                        Console.WriteLine("Entrée invalide.");
                    break;

                    case "3" :
                    Console.Write("Entrez a : ");
                    bool okA = int.TryParse(Console.ReadLine(), out int a);
                    Console.Write("Entrez b : ");
                    bool okB = int.TryParse(Console.ReadLine(), out int b);
                    if(okA && okB)
                        {
                            Console.Write($"PGCD({a}, {b}) = {MathsUtils.PGCD(a, b)}");
                        }
                    else
                        {
                            Console.Write("Entrée invalide ");
                        }
                    break;

                    case "4" :
                    Console.WriteLine("Nombre de termes : ");
                    if(int.TryParse(Console.ReadLine(), out int fn2) && fn2 > 0)
                        {
                            var suite = MathsUtils.Fibonacci(fn2); // ❌ ERREUR 3 : MathsUtils.() → MathsUtils.Fibonacci()
                            Console.WriteLine("Suite : "+ string.Join(", ", suite)); // affiche les termes séparés par une virgule
                        }
                    else
                        {
                            Console.WriteLine("Entrée invalide. n doit être > 0");
                        }    
                    break;

                    case "0" :  // L'user a choisi de quitter
                    continuer = false;
                    Console.WriteLine("Au revoir !");
                    break;

                    default :
                    Console.WriteLine("Choix invalide. Veuillez entrer 0, 1, 2, 3 ou 4.");
                    break;
                }

                if (continuer)
                {
                    Console.WriteLine("\nAppuyez sur une touche pour continuer..."); // Invite à continuer
                    Console.ReadKey();               // Attend l'appui sur n'importe quelle touche avant de reboucler
                }
            }
        }
    }
} // accolade fermante du namespace