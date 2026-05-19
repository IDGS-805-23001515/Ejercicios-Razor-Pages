using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Text;

namespace PracticaRazor.Pages
{
    public class BinomioModel : PageModel
    {
        [BindProperty] public double A { get; set; }
        [BindProperty] public double B { get; set; }
        [BindProperty] public double X { get; set; }
        [BindProperty] public double Y { get; set; }
        [BindProperty] public int N { get; set; }

        public double? ResultadoDirecto { get; set; }
        public double? ResultadoExpandido { get; set; }
        public string DesarrolloHtml { get; set; }

        public void OnGet() { }

        public void OnPost()
        {
            if (N < 0) return;

            // Método Directo
            ResultadoDirecto = Math.Pow((A * X) + (B * Y), N);

            // Método Expandido
            double sumaTotal = 0;
            StringBuilder sb = new StringBuilder();

            for (int k = 0; k <= N; k++)
            {
                double comb = CalcularCombinacion(N, k);
                double termA = Math.Pow(A * X, N - k);
                double termB = Math.Pow(B * Y, k);

                sumaTotal += comb * termA * termB;

                sb.Append($"<span class='badge bg-secondary p-2 m-1'>Term {k + 1}:</span> {comb} ∙ ({A}∙{X})<sup>{N - k}</sup> ∙ ({B}∙{Y})<sup>{k}</sup>");
                if (k < N) sb.Append("<br/> <div class='text-center my-1 text-primary fw-bold'>+</div> ");
            }

            ResultadoExpandido = sumaTotal;
            DesarrolloHtml = sb.ToString();
        }

        private double CalcularCombinacion(int n, int k)
        {
            return Factorial(n) / (Factorial(k) * Factorial(n - k));
        }

        private double Factorial(int num)
        {
            double res = 1;
            for (int i = 1; i <= num; i++) res *= i;
            return res;
        }
    }
}