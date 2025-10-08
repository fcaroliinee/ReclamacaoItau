using ReclamacaoItau.API.Requests;
using ReclamacaoItau.Application.Service;
using Xunit;

namespace ReclamacaoItau.Tests.Service
{
    public class ClassificadorServiceTests
    {
        private readonly ClassificadorService _service;

        public ClassificadorServiceTests()
        {
            _service = new ClassificadorService();
        }

        [Fact]
        public async Task ClassificarReclamacaoAsync_DeveRetornarCategoriasCorretas()
        {
            // Arrange
            var request = new ReclamacaoRequest
            {
                Texto = "Estou com problemas para acessar minha conta e o aplicativo está travando."
            };

            // Act
            var response = await _service.ClassificarReclamacaoAsync(request);

            // Assert
            Assert.Contains("acesso", response.CategoriasEncontradas);
            Assert.Contains("aplicativo", response.CategoriasEncontradas);
            Assert.DoesNotContain("cobrança", response.CategoriasEncontradas);
        }

        [Fact]
        public async Task ClassificarReclamacaoAsync_SemPalavrasChave_DeveRetornarMensagem()
        {
            // Arrange
            var request = new ReclamacaoRequest
            {
                Texto = "Mensagem totalmente irrelevante"
            };

            // Act
            var response = await _service.ClassificarReclamacaoAsync(request);

            // Assert
            Assert.Single(response.CategoriasEncontradas);
            Assert.Equal("Nenhuma palavra encontrada", response.CategoriasEncontradas[0]);
        }

        [Fact]
        public async Task ClassificarReclamacaoAsync_TextoVazioOuNulo_DeveRetornarMensagem()
        {
            // Arrange
            var requestNulo = new ReclamacaoRequest { Texto = null };
            var requestVazio = new ReclamacaoRequest { Texto = "" };

            // Act
            var responseNulo = await _service.ClassificarReclamacaoAsync(requestNulo);
            var responseVazio = await _service.ClassificarReclamacaoAsync(requestVazio);

            // Assert
            Assert.Single(responseNulo.CategoriasEncontradas);
            Assert.Equal("Nenhuma palavra encontrada", responseNulo.CategoriasEncontradas[0]);

            Assert.Single(responseVazio.CategoriasEncontradas);
            Assert.Equal("Nenhuma palavra encontrada", responseVazio.CategoriasEncontradas[0]);
        }
    }
}

