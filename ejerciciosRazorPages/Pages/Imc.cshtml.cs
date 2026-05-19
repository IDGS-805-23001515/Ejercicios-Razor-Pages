using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PracticaRazor.Pages
{
    public class ImcModel : PageModel
    {
        [BindProperty]
        public double? Peso { get; set; }

        [BindProperty]
        public double? Altura { get; set; }

        public double? ImcResult { get; set; }
        public string Clasificacion { get; set; }
        public string Recomendacion { get; set; }

        public void OnGet() { }

        public void OnPost()
        {
            if (Peso.HasValue && Altura.HasValue && Altura > 0)
            {
                ImcResult = Peso.Value / (Altura.Value * Altura.Value);
                EvaluarIMC(ImcResult.Value);
            }
        }

        private void EvaluarIMC(double imc)
        {
            if (imc < 18)
            {
                Clasificacion = "Peso Bajo";
                Recomendacion = "Es importante mantener una dieta equilibrada y consultar a un especialista.";
            }
            else if (imc >= 18 && imc < 25)
            {
                Clasificacion = "Peso Normal";
                Recomendacion = "¡Excelente! Mantén tus buenos hábitos alimenticios y de ejercicio.";
            }
            else if (imc >= 25 && imc < 27)
            {
                Clasificacion = "Sobrepeso";
                Recomendacion = "Considera realizar más actividad física y moderar las porciones de comida.";
            }
            else if (imc >= 27 && imc < 30)
            {
                Clasificacion = "Obesidad grado I";
                Recomendacion = "Se recomienda buscar orientación para evitar complicaciones de salud.";
            }
            else if (imc >= 30 && imc < 40)
            {
                Clasificacion = "Obesidad grado II";
                Recomendacion = "Se sugiere un plan de intervención formal con profesionales médicos.";
            }
            else
            {
                Clasificacion = "Obesidad grado III (Mórbida)";
                Recomendacion = "Atención médica prioritaria requerida para resguardar tu salud integral.";
            }
        }
    }
}