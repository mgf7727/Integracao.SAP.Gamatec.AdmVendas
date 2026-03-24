using Microsoft.EntityFrameworkCore;
using SAP.Model;

namespace SAP.Tests.Integration
{
	/// <summary>
	/// Testes de integração para IntegrationDBContext usando EF Core InMemory.
	/// Valida CRUD completo na tabela LogApi.
	/// </summary>
	public class IntegrationDBContextTests : IDisposable
	{
		private readonly IntegrationDBContext _contexto;

		public IntegrationDBContextTests()
		{
			var opcoes = new DbContextOptionsBuilder<IntegrationDBContext>()
				.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
				.Options;

			_contexto = new IntegrationDBContext(opcoes);
		}

		public void Dispose()
		{
			_contexto.Dispose();
		}

		#region Create

		/// <summary>
		/// Cenário: inserir um registro de log na tabela LogApi.
		/// Resultado esperado: registro salvo e recuperável pelo ID.
		/// </summary>
		[Fact]
		public async Task LogApi_Inserir_RegistroSalvoComSucesso()
		{
			// Arrange
			var log = new LogApi
			{
				Date = new DateTime(2025, 7, 10, 14, 30, 0),
				ApiToken = "token_teste_123",
				ApiName = "RFC_400_ConsultaCliente",
				ApiAction = "POST",
				AppFilter = "BUKRS=BM20",
				AppReturnRegisterNumber = "10",
				UserName = "sistema_gamatec"
			};

			// Act
			_contexto.LogApi.Add(log);
			await _contexto.SaveChangesAsync();

			// Assert
			var registroSalvo = await _contexto.LogApi.FirstOrDefaultAsync(l => l.ApiName == "RFC_400_ConsultaCliente");
			Assert.NotNull(registroSalvo);
			Assert.Equal("POST", registroSalvo.ApiAction);
			Assert.Equal("10", registroSalvo.AppReturnRegisterNumber);
			Assert.Equal("sistema_gamatec", registroSalvo.UserName);
		}

		#endregion

		#region Read

		/// <summary>
		/// Cenário: consultar logs por nome da API.
		/// Resultado esperado: retorna apenas os registros filtrados.
		/// </summary>
		[Fact]
		public async Task LogApi_ConsultarPorApiName_RetornaFiltrado()
		{
			// Arrange
			_contexto.LogApi.AddRange(
				new LogApi { ApiName = "RFC_400_ConsultaCliente", ApiAction = "POST", Date = DateTime.Now, UserName = "user1", ApiToken = "t1", AppFilter = "", AppReturnRegisterNumber = "0" },
				new LogApi { ApiName = "RFC_410_ConsultaProduto", ApiAction = "POST", Date = DateTime.Now, UserName = "user2", ApiToken = "t2", AppFilter = "", AppReturnRegisterNumber = "0" },
				new LogApi { ApiName = "RFC_400_ConsultaCliente", ApiAction = "POST", Date = DateTime.Now, UserName = "user3", ApiToken = "t3", AppFilter = "", AppReturnRegisterNumber = "0" }
			);
			await _contexto.SaveChangesAsync();

			// Act
			var resultado = await _contexto.LogApi
				.Where(l => l.ApiName == "RFC_400_ConsultaCliente")
				.ToListAsync();

			// Assert
			Assert.Equal(2, resultado.Count);
			Assert.All(resultado, r => Assert.Equal("RFC_400_ConsultaCliente", r.ApiName));
		}

		/// <summary>
		/// Cenário: tabela vazia — consulta não retorna registros.
		/// Resultado esperado: lista vazia, sem exceção.
		/// </summary>
		[Fact]
		public async Task LogApi_TabelaVazia_RetornaListaVazia()
		{
			// Act
			var resultado = await _contexto.LogApi.ToListAsync();

			// Assert
			Assert.NotNull(resultado);
			Assert.Empty(resultado);
		}

		#endregion

		#region Update

		/// <summary>
		/// Cenário: atualizar campo de um log existente.
		/// Resultado esperado: valor atualizado persistido.
		/// </summary>
		[Fact]
		public async Task LogApi_Atualizar_CampoModificado()
		{
			// Arrange
			var log = new LogApi
			{
				ApiName = "RFC_500_Pedido",
				ApiAction = "POST",
				AppReturnRegisterNumber = "0",
				Date = DateTime.Now,
				UserName = "user_teste",
				ApiToken = "token_teste",
				AppFilter = ""
			};
			_contexto.LogApi.Add(log);
			await _contexto.SaveChangesAsync();

			// Act
			log.AppReturnRegisterNumber = "1";
			_contexto.LogApi.Update(log);
			await _contexto.SaveChangesAsync();

			// Assert
			var registroAtualizado = await _contexto.LogApi.FindAsync(log.LogId);
			Assert.NotNull(registroAtualizado);
			Assert.Equal("1", registroAtualizado.AppReturnRegisterNumber);
		}

		#endregion

		#region Delete

		/// <summary>
		/// Cenário: remover um log existente.
		/// Resultado esperado: registro não encontrado após remoção.
		/// </summary>
		[Fact]
		public async Task LogApi_Remover_RegistroNaoEncontrado()
		{
			// Arrange
			var log = new LogApi
			{
				ApiName = "RFC_010_ConsultaGrupoDinamico",
				ApiAction = "POST",
				Date = DateTime.Now,
				UserName = "user_teste",
				ApiToken = "token_teste",
				AppFilter = "",
				AppReturnRegisterNumber = "0"
			};
			_contexto.LogApi.Add(log);
			await _contexto.SaveChangesAsync();
			var idSalvo = log.LogId;

			// Act
			_contexto.LogApi.Remove(log);
			await _contexto.SaveChangesAsync();

			// Assert
			var registroRemovido = await _contexto.LogApi.FindAsync(idSalvo);
			Assert.Null(registroRemovido);
		}

		#endregion

		#region Contagem

		/// <summary>
		/// Cenário: contar registros após múltiplas inserções.
		/// Resultado esperado: contagem correta.
		/// </summary>
		[Fact]
		public async Task LogApi_MultiplaInsercao_ContagemCorreta()
		{
			// Arrange
			for (int i = 1; i <= 5; i++)
			{
				_contexto.LogApi.Add(new LogApi
				{
					ApiName = $"API_{i}",
					ApiAction = "POST",
					Date = DateTime.Now,
					UserName = "user_teste",
					ApiToken = $"token_{i}",
					AppFilter = "",
					AppReturnRegisterNumber = "0"
				});
			}
			await _contexto.SaveChangesAsync();

			// Act
			var total = await _contexto.LogApi.CountAsync();

			// Assert
			Assert.Equal(5, total);
		}

		#endregion
	}
}
