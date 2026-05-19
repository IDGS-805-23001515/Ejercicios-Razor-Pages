using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Linq;

namespace PracticaRazor.Pages
{
    public class ArreglosModel : PageModel
    {
        public int[] Original { get; set; } = new int[20];
        public int[] Ordenado { get; set; } = new int[20];
        public int Suma { get; set; }
        public double Promedio { get; set; }
        public string Moda { get; set; }
        public double Mediana { get; set; }

        public void OnGet()
        {
            CalcularEstadisticas();
        }

        public void OnPost()
        {
            CalcularEstadisticas();
        }

        private void CalcularEstadisticas()
        {
            Random rnd = new Random();
            for (int i = 0; i < 20; i++)
            {
                Original[i] = rnd.Next(0, 101);
            }

            Suma = Original.Sum();
            Promedio = Original.Average();

            Ordenado = (int[])Original.Clone();
            Array.Sort(Ordenado);

            // Mediana para 20 elementos (posiciones centrales indexadas en 9 y 10)
            Mediana = (Ordenado[9] + Ordenado[10]) / 2.0;

            // Moda
            var grupos = Original.GroupBy(n => n)
                                 .Select(g => new { Numero = g.Key, Frecuencia = g.Count() })
                                 .ToList();

            int maxFrec = grupos.Max(g => g.Frecuencia);

            if (maxFrec == 1)
            {
                Moda = "No hay elementos repetidos.";
            }
            else
            {
                var modas = grupos.Where(g => g.Frecuencia == maxFrec).Select(g => g.Numero);
                Moda = string.Join(", ", modas) + $" (Repetidos {maxFrec} veces)";
            }
        }
    }
}