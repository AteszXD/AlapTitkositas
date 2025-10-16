using System;
using System.Net.Http.Headers;
using System.Reflection;

namespace Titkositas
{
    internal class Program
    {
        static string abc = "aábcdeéfghiíjklmnoóöőpqrstuúüűvwxyz";
        static void Main(string[] _)
        {
            Console.Write("Írja be a titkoító számot: ");
            int userCodeNum = int.Parse(Console.ReadLine());
            Console.Write("Írja be a titkosítandó szöveget: ");
            string userCodeText = Console.ReadLine();
            Console.Write($"{userCodeText} titkosítva: {Encryptor(userCodeText, userCodeNum)}");
        }

        /// <summary>
        /// Titkosít egy adott szöveget úgy hogy a betűket eltolja n hellyel az ábécében
        /// </summary>
        /// <param name="s"></param>
        /// <param name="n"></param>
        /// <returns>Titkosított szöveg</returns>
        static string Encryptor(string s, int n)
        {
            string sikret = "";
            for (int i = 0; i < s.Length; i++)
            {
                if (!abc.Contains(s.ToLower()[i].ToString())) // Ha a karakter nincs benne az abc-ben, akkor nem titkosítjuk
                {
                    sikret += s[i];
                }
                else
                {
                    int oldIndex = abc.IndexOf(s.ToLower()[i]); // A megkapott betű indexe az abc-ben

                    int offset = int.Parse(n.ToString()[(i % 4)].ToString()); // Az eltolás

                    int newIndex = (oldIndex + offset) % abc.Length; // Az új index

                    // Console.WriteLine("oldindex: " + oldIndex + ", " + "offset: " + offset + ", " + "newindex: " + newIndex + ", ");

                    string newLetter = abc[newIndex].ToString();
                    sikret += newLetter;
                }
            }
            return sikret;
        }
    }
}