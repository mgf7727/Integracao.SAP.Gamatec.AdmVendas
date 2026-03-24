using Newtonsoft.Json.Linq;
using SAP.SAPERPConnect.RFCs;

namespace SAP.Tests.Unit.Validators
{
	/// <summary>
	/// Testes unitários para ValidaJson.DataFildValidate
	/// Cobre caminhos: campo existente, campo vazio, campo ausente,
	/// campo obrigatório, campo opcional e padding.
	/// </summary>
	public class ValidaJsonTests
	{
		/// <summary>
		/// Cenário: campo obrigatório existe e tem valor.
		/// Resultado esperado: Exist=true, valor preenchido, sem erro.
		/// </summary>
		[Fact]
		public void DataFildValidate_CampoObrigatorioComValor_RetornaExistTrue()
		{
			// Arrange
			var json = JObject.Parse("{ \"HEADER\": { \"CODIGO\": \"12345\" } }");
			var erros = new List<string>();

			// Act
			var resultado = ValidaJson.DataFildValidate(json, "HEADER", "CODIGO", 0, true, ref erros);

			// Assert
			Assert.True(resultado.Exist);
			Assert.Equal("CODIGO", resultado.FieldName);
			Assert.Equal("12345", resultado.FieldValue);
			Assert.Null(resultado.MessageError);
			Assert.Empty(erros);
		}

		/// <summary>
		/// Cenário: campo obrigatório existe mas está vazio.
		/// Resultado esperado: Exist=false, mensagem de erro adicionada.
		/// </summary>
		[Fact]
		public void DataFildValidate_CampoObrigatorioVazio_RetornaErro()
		{
			// Arrange
			var json = JObject.Parse("{ \"HEADER\": { \"CODIGO\": \"   \" } }");
			var erros = new List<string>();

			// Act
			var resultado = ValidaJson.DataFildValidate(json, "HEADER", "CODIGO", 0, true, ref erros);

			// Assert
			Assert.False(resultado.Exist);
			Assert.NotNull(resultado.MessageError);
			Assert.Contains("CODIGO", resultado.MessageError);
			Assert.Single(erros);
		}

		/// <summary>
		/// Cenário: campo obrigatório não existe no JSON.
		/// Resultado esperado: Exist=false, mensagem de erro adicionada.
		/// </summary>
		[Fact]
		public void DataFildValidate_CampoObrigatorioAusente_RetornaErro()
		{
			// Arrange
			var json = JObject.Parse("{ \"HEADER\": { \"OUTRO\": \"valor\" } }");
			var erros = new List<string>();

			// Act
			var resultado = ValidaJson.DataFildValidate(json, "HEADER", "CODIGO", 0, true, ref erros);

			// Assert
			Assert.False(resultado.Exist);
			Assert.NotNull(resultado.MessageError);
			Assert.Contains("CODIGO", resultado.MessageError);
			Assert.Single(erros);
		}

		/// <summary>
		/// Cenário: campo opcional ausente.
		/// Resultado esperado: Exist=false, sem mensagem de erro.
		/// </summary>
		[Fact]
		public void DataFildValidate_CampoOpcionalAusente_SemErro()
		{
			// Arrange
			var json = JObject.Parse("{ \"HEADER\": { \"OUTRO\": \"valor\" } }");
			var erros = new List<string>();

			// Act
			var resultado = ValidaJson.DataFildValidate(json, "HEADER", "CODIGO", 0, false, ref erros);

			// Assert
			Assert.False(resultado.Exist);
			Assert.Null(resultado.MessageError);
			Assert.Empty(erros);
		}

		/// <summary>
		/// Cenário: campo com PadLeft aplicado.
		/// Resultado esperado: valor com zeros à esquerda até o tamanho definido.
		/// </summary>
		[Fact]
		public void DataFildValidate_ComPadLeft_AplicaZerosAEsquerda()
		{
			// Arrange
			var json = JObject.Parse("{ \"HEADER\": { \"NUMERO\": \"42\" } }");
			var erros = new List<string>();

			// Act
			var resultado = ValidaJson.DataFildValidate(json, "HEADER", "NUMERO", 10, false, ref erros);

			// Assert
			Assert.True(resultado.Exist);
			Assert.Equal("0000000042", resultado.FieldValue);
			Assert.Equal(10, resultado.FieldValue.Length);
			Assert.Empty(erros);
		}

		/// <summary>
		/// Cenário: campo sem PadLeft (PadLeft = 0).
		/// Resultado esperado: valor original mantido sem alteração.
		/// </summary>
		[Fact]
		public void DataFildValidate_SemPadLeft_MantemValorOriginal()
		{
			// Arrange
			var json = JObject.Parse("{ \"HEADER\": { \"NOME\": \"Teste\" } }");
			var erros = new List<string>();

			// Act
			var resultado = ValidaJson.DataFildValidate(json, "HEADER", "NOME", 0, false, ref erros);

			// Assert
			Assert.True(resultado.Exist);
			Assert.Equal("Teste", resultado.FieldValue);
			Assert.Empty(erros);
		}

		/// <summary>
		/// Cenário: múltiplos campos obrigatórios ausentes acumulam erros.
		/// Resultado esperado: lista de erros com 2 mensagens.
		/// </summary>
		[Fact]
		public void DataFildValidate_MultiplosErros_AcumulaNaLista()
		{
			// Arrange
			var json = JObject.Parse("{ \"HEADER\": { } }");
			var erros = new List<string>();

			// Act
			ValidaJson.DataFildValidate(json, "HEADER", "CAMPO1", 0, true, ref erros);
			ValidaJson.DataFildValidate(json, "HEADER", "CAMPO2", 0, true, ref erros);

			// Assert
			Assert.Equal(2, erros.Count);
			Assert.Contains(erros, e => e.Contains("CAMPO1"));
			Assert.Contains(erros, e => e.Contains("CAMPO2"));
		}
	}
}
