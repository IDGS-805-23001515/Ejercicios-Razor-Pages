using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace PracticaRazor.Pages
{
    public class CesarModel : PageModel
    {
        [BindProperty] public string Mensaje { get; set; }
        [BindProperty] public int Desplazamiento { get; set; }
        [BindProperty] public string Accion { get; set; }

        public string Resultado { get; set; }

        private const string AlfabetoMayus = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string AlfabetoMinus = "abcdefghijklmnopqrstuvwxyz";

        public void OnGet() { }

        public void OnPost()
        {
            if (string.IsNullOrEmpty(Mensaje)) return;

            StringBuilder sb = new StringBuilder();
            int n = Desplazamiento % 26;
            if (n < 0) n += 26;

            if (Accion == "Descifrar")
            {
                n = 26 - n;
            }

            foreach (char c in Mensaje)
            {
                if (char.IsUpper(c))
                {
                    int index = AlfabetoMayus.IndexOf(c);
                    int newIndex = (index + n) % 26;
                    sb.Append(AlfabetoMayus[newIndex]);
                }
                else if (char.IsLower(c))
                {
                    int index = AlfabetoMinus.IndexOf(c);
                    int newIndex = (index + n) % 26;
                    sb.Append(AlfabetoMinus[newIndex]);
                }
                else
                {
                    sb.Append(c); // Mantiene los espacios intactos tal como pide la rúbrica
                }
            }

            Resultado = sb.ToString();
        }
    }
}