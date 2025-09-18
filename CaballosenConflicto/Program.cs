using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    // Asignación columna letra (A-H) a número (1-8)
    static int ColLetterToInt(char c) => char.ToUpper(c) - 'A' + 1;
    // Asignación número de columna a letra
    static char ColIntToLetter(int col) => (char)('A' + col - 1);

    static void Main()
    {
        Console.Write("Ingrese ubicación de los caballos: ");
        string input = Console.ReadLine() ?? "";
        Console.WriteLine(input);

        // separa por comas y quita espacios
        var tokens = input
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(t => t.Trim())
            // letra + numero
            .Where(t => t.Length >= 2)  
            .ToList();

        // muestra de caballos en el orden digitado
        var knights = new List<(string token, int col, int row)>();
        var posRegex = new Regex(@"^([A-Ha-h])\s*([1-8])$");

        foreach (var t in tokens)
        {
            var m = posRegex.Match(t);
            if (!m.Success)
            {
                continue;
            }
            char letter = m.Groups[1].Value[0];
            int row = int.Parse(m.Groups[2].Value);
            int col = ColLetterToInt(letter);
            knights.Add((token: t.ToUpper(), col: col, row: row));
        }

        var moves = new (int dc, int dr)[]
        {
            (1,2),(2,1),(-1,2),(-2,1),(1,-2),(2,-1),(-1,-2),(-2,-1)
        };

        foreach (var k in knights)
        {
            Console.Write($"Analizando Caballo en {k.row}{ColIntToLetter(k.col)} =>");

            var conflicts = new List<(int row, int col, string text)>();

            foreach (var other in knights)
            {
                if (other.col == k.col && other.row == k.row) continue;
               
                foreach (var mv in moves)
                {
                    if (k.col + mv.dc == other.col && k.row + mv.dr == other.row)
                    {
                        conflicts.Add((other.row, other.col, $"{other.row}{ColIntToLetter(other.col)}"));
                        break;
                    }
                }
            }

            var ordered = conflicts
                .OrderByDescending(c => c.row)
                .ThenBy(c => c.col)
                .ToList();

            foreach (var c in ordered)
            {
                Console.Write(" Conflicto con " + c.text);
            }
            Console.WriteLine();
        }
    }
}
