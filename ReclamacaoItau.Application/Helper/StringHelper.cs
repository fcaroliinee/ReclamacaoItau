using System.Globalization;
using System.Text;

namespace ReclamacaoItau.Application.Helper
{
    public class StringHelper
    {
        public static string RemoverAcentos(string texto)
        {
            return new string(
                texto.Normalize(NormalizationForm.FormD)
                     .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                     .ToArray()
            );
        }
    }
}
