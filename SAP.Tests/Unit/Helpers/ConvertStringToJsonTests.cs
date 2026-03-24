using System.Data;
using SAP.Helpers;

namespace SAP.Tests.Unit.Helpers
{
	/// <summary>
	/// Testes unitários para ConvertStringToJson.
	/// Cobre: StringToJson (1 e 2 parâmetros), TableToJson,
	/// ListToJson (1 e 2 parâmetros) e LowercaseContractResolver.
	/// </summary>
	public class ConvertStringToJsonTests
	{
		#region StringToJson (1 parâmetro)

		/// <summary>
		/// Cenário: converte string simples para objeto com MSG.
		/// Resultado esperado: propriedade MSG preenchida.
		/// </summary>
		[Fact]
		public void StringToJson_ComMensagem_RetornaObjetoComMSG()
		{
			// Act
			var resultado = ConvertStringToJson.StringToJson("Operação realizada com sucesso.");

			// Assert
			Assert.NotNull(resultado);
			Assert.Equal("Operação realizada com sucesso.", resultado.MSG);
		}

		/// <summary>
		/// Cenário: converte string vazia.
		/// Resultado esperado: MSG vazia, mas não nula.
		/// </summary>
		[Fact]
		public void StringToJson_ComStringVazia_RetornaMSGVazia()
		{
			// Act
			var resultado = ConvertStringToJson.StringToJson("");

			// Assert
			Assert.NotNull(resultado);
			Assert.Equal("", resultado.MSG);
		}

		#endregion

		#region StringToJson (2 parâmetros)

		/// <summary>
		/// Cenário: converte ID + mensagem para objeto.
		/// Resultado esperado: ID e MSG preenchidos corretamente.
		/// </summary>
		[Fact]
		public void StringToJson_ComIdEMensagem_RetornaObjetoCompleto()
		{
			// Act
			var resultado = ConvertStringToJson.StringToJson("E", "Erro na operação.");

			// Assert
			Assert.NotNull(resultado);
			Assert.Equal("E", resultado.ID);
			Assert.Equal("Erro na operação.", resultado.MSG);
		}

		#endregion

		#region TableToJson

		/// <summary>
		/// Cenário: converte DataTable com dados para lista de dicionários.
		/// Resultado esperado: propriedades em lowercase, valores corretos.
		/// </summary>
		[Fact]
		public void TableToJson_ComDados_RetornaListaComChavesMinusculas()
		{
			// Arrange
			var tabela = new DataTable();
			tabela.Columns.Add("NOME", typeof(string));
			tabela.Columns.Add("CODIGO", typeof(string));
			tabela.Rows.Add("Produto A", "001");
			tabela.Rows.Add("Produto B", "002");

			// Act
			var resultado = ConvertStringToJson.TableToJson(tabela);

			// Assert
			Assert.NotNull(resultado);
			Assert.Equal(2, resultado.Count);
			Assert.True(resultado[0].ContainsKey("nome"));
			Assert.True(resultado[0].ContainsKey("codigo"));
			Assert.Equal("Produto A", resultado[0]["nome"]);
			Assert.Equal("001", resultado[0]["codigo"]);
		}

		/// <summary>
		/// Cenário: converte DataTable vazia.
		/// Resultado esperado: lista vazia (sem exceção).
		/// </summary>
		[Fact]
		public void TableToJson_TabelaVazia_RetornaListaVazia()
		{
			// Arrange
			var tabela = new DataTable();
			tabela.Columns.Add("CAMPO1", typeof(string));

			// Act
			var resultado = ConvertStringToJson.TableToJson(tabela);

			// Assert
			Assert.NotNull(resultado);
			Assert.Empty(resultado);
		}

		#endregion

		#region ListToJson (1 parâmetro)

		/// <summary>
		/// Cenário: converte lista de strings para JSON com ID="W".
		/// Resultado esperado: cada item com id="w" e msg correspondente (lowercase).
		/// </summary>
		[Fact]
		public void ListToJson_ComLista_RetornaItensComIdW()
		{
			// Arrange
			var lista = new List<string> { "Aviso 1", "Aviso 2" };

			// Act
			var resultado = ConvertStringToJson.ListToJson(lista);

			// Assert
			Assert.NotNull(resultado);
			Assert.Equal(2, resultado.Count);
			Assert.Equal("W", resultado[0]["id"]);
			Assert.Equal("Aviso 1", resultado[0]["msg"]);
			Assert.Equal("W", resultado[1]["id"]);
			Assert.Equal("Aviso 2", resultado[1]["msg"]);
		}

		#endregion

		#region ListToJson (2 parâmetros)

		/// <summary>
		/// Cenário: converte lista de mensagens com tipo de erro customizado.
		/// Resultado esperado: cada item com o tipo de erro informado.
		/// </summary>
		[Fact]
		public void ListToJson_ComTipoErro_RetornaItensComTipoCorreto()
		{
			// Arrange
			var lista = new List<string> { "Erro campo X", "Erro campo Y" };

			// Act
			var resultado = ConvertStringToJson.ListToJson("E", lista);

			// Assert
			Assert.NotNull(resultado);
			Assert.Equal(2, resultado.Count);
			Assert.Equal("E", resultado[0]["id"]);
			Assert.Equal("Erro campo X", resultado[0]["msg"]);
		}

		/// <summary>
		/// Cenário: lista vazia não deve gerar exceção.
		/// Resultado esperado: lista JSON vazia.
		/// </summary>
		[Fact]
		public void ListToJson_ComListaVazia_RetornaListaVazia()
		{
			// Arrange
			var lista = new List<string>();

			// Act
			var resultado = ConvertStringToJson.ListToJson("S", lista);

			// Assert
			Assert.NotNull(resultado);
			Assert.Empty(resultado);
		}

		#endregion
	}
}
