using ReclamacaoItau.API.Requests;
using ReclamacaoItau.API.Responses;

namespace ReclamacaoItau.Application.Contract
{
    public interface IClassificadorService
    {
        Task<ReclamacaoResponse> ClassificarReclamacaoAsync(ReclamacaoRequest request);
        Task<ReclamacaoResponse> ClassificarReclamacaoForeachAsync(ReclamacaoRequest request);
    }
}
