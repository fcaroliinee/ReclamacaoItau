using ReclamacaoItau.API.Requests;
using ReclamacaoItau.API.Responses;
using ReclamacaoItau.Application.Contract;
using ReclamacaoItau.Application.Helper;
using System.Globalization;
using System.Text;

namespace ReclamacaoItau.Application.Service
{
    public class ClassificadorService : IClassificadorService
    {
        public async Task<ReclamacaoResponse> ClassificarReclamacaoAsync(ReclamacaoRequest request)
        {
            var response = new ReclamacaoResponse();

            if (string.IsNullOrWhiteSpace(request.Texto))
            {
                response.CategoriasEncontradas!.Add("Nenhuma palavra encontrada");
                return await Task.FromResult(response);
            }

            var textoNormalizado = StringHelper.RemoverAcentos(request.Texto.ToLower());

            var categoriasEncontradas = _categorias
                .Where(c => c.Value.Any(p => textoNormalizado.Contains(StringHelper.RemoverAcentos(p.ToLower()))))
                .Select(c => c.Key)
                .ToList();

            if (!categoriasEncontradas.Any())
                categoriasEncontradas.Add("Nenhuma palavra encontrada");

            response.CategoriasEncontradas = categoriasEncontradas;

            return await Task.FromResult(response);
        }

        public async Task<ReclamacaoResponse> ClassificarReclamacaoForeachAsync(ReclamacaoRequest request)
        {
            var response = new ReclamacaoResponse();

            if (string.IsNullOrWhiteSpace(request.Texto))
            {
                response.CategoriasEncontradas.Add("Nenhuma palavra encontrada");
                return await Task.FromResult(response);
            }

            var textoNormalizado = StringHelper.RemoverAcentos(request.Texto.ToLower());

            foreach (var categoria in _categorias)
            {
                foreach (var palavra in categoria.Value)
                {
                    if (textoNormalizado.Contains(StringHelper.RemoverAcentos(palavra.ToLower())))
                    {
                        response.CategoriasEncontradas.Add(categoria.Key);
                        break;
                    }
                }
            }

            if (!response.CategoriasEncontradas.Any())
                response.CategoriasEncontradas.Add("Nenhuma palavra encontrada");

            return await Task.FromResult(response);
        }

        private static readonly Dictionary<string, List<string>> _categorias = new()
        {
            { "imobiliário", new List<string> { "credito imobiliario", "casa", "casas", "apartamento", "apartamentos" } },
            { "seguros", new List<string> { "resgate", "capitalizacao", "socorro" } },
            { "cobrança", new List<string> { "fatura", "cobranca", "valor", "indevido" } },
            { "acesso", new List<string> { "acessar", "login", "senha" } },
            { "aplicativo", new List<string> { "app", "aplicativo", "travando", "erro" } },
            { "fraude", new List<string> { "fatura", "nao reconhece divida", "fraude" } }
        };
    }
}
