using System.Data;
using SAP.Model;

namespace SAP.Tests.Unit.Models
{
	/// <summary>
	/// Testes unitários para OBJReturn — objeto de retorno padrão da API.
	/// Valida instanciação, valores default, manipulação de coleções
	/// e cenários de retorno de erro e sucesso.
	/// </summary>
	public class OBJReturnTests
	{
		#region Instanciação e valores default

		/// <summary>
		/// Cenário: instanciar OBJReturn sem definir propriedades.
		/// Resultado esperado: propriedades nulas/zero por padrão.
		/// </summary>
		[Fact]
		public void OBJReturn_Instanciacao_PropriedadesNulasPorPadrao()
		{
			// Act
			var obj = new OBJReturn();

			// Assert
			Assert.Null(obj.DocNumber);
			Assert.Null(obj.Message);
			Assert.Null(obj.ErrorMsg);
			Assert.Null(obj.Table);
			Assert.Equal(0, obj.StCode);
		}

		#endregion

		#region Cenário de sucesso

		/// <summary>
		/// Cenário: simular retorno de sucesso de uma consulta RFC.
		/// Resultado esperado: StCode=200, Message nula, Table com dados.
		/// </summary>
		[Fact]
		public void OBJReturn_RetornoSucesso_ContemTabelaEStatusCode200()
		{
			// Arrange
			var tabela = new DataTable();
			tabela.Columns.Add("KUNNR", typeof(string));
			tabela.Rows.Add("0000012345");

			// Act
			var obj = new OBJReturn
			{
				StCode = 200,
				Message = null,
				Table = new List<DataTable> { tabela },
				ErrorMsg = null
			};

			// Assert
			Assert.Equal(200, obj.StCode);
			Assert.Null(obj.Message);
			Assert.NotNull(obj.Table);
			Assert.Single(obj.Table);
			Assert.Equal(1, obj.Table[0].Rows.Count);
			Assert.Equal("0000012345", obj.Table[0].Rows[0]["KUNNR"]);
		}

		#endregion

		#region Cenário de erro

		/// <summary>
		/// Cenário: simular retorno de erro com mensagem e lista de erros.
		/// Resultado esperado: StCode=400, Message preenchida, ErrorMsg com itens.
		/// </summary>
		[Fact]
		public void OBJReturn_RetornoErro_ContemMensagemEListaDeErros()
		{
			// Act
			var obj = new OBJReturn
			{
				StCode = 400,
				Message = "Erro na validação dos campos.",
				ErrorMsg = new List<string>
				{
					"O preenchimento do campo BUKRS é obrigatório.",
					"O preenchimento do campo KUNNR é obrigatório."
				},
				Table = null
			};

			// Assert
			Assert.Equal(400, obj.StCode);
			Assert.Equal("Erro na validação dos campos.", obj.Message);
			Assert.NotNull(obj.ErrorMsg);
			Assert.Equal(2, obj.ErrorMsg.Count);
			Assert.Null(obj.Table);
		}

		/// <summary>
		/// Cenário: simular retorno de erro interno do SAP.
		/// Resultado esperado: StCode=500.
		/// </summary>
		[Fact]
		public void OBJReturn_ErroInternoSAP_StatusCode500()
		{
			// Act
			var obj = new OBJReturn
			{
				StCode = 500,
				Message = "Erro na RFC SAP. Timeout na conexão.",
				Table = null
			};

			// Assert
			Assert.Equal(500, obj.StCode);
			Assert.Contains("RFC SAP", obj.Message);
		}

		#endregion

		#region DocNumber

		/// <summary>
		/// Cenário: retorno de criação de pedido com número do documento.
		/// Resultado esperado: DocNumber preenchido.
		/// </summary>
		[Fact]
		public void OBJReturn_CriacaoPedido_DocNumberPreenchido()
		{
			// Act
			var obj = new OBJReturn
			{
				StCode = 200,
				DocNumber = "0000054321",
				Message = "Pedido criado com sucesso."
			};

			// Assert
			Assert.Equal("0000054321", obj.DocNumber);
			Assert.Equal(200, obj.StCode);
		}

		#endregion

		#region Múltiplas tabelas

		/// <summary>
		/// Cenário: retorno com múltiplas tabelas (ex: cabeçalho + itens).
		/// Resultado esperado: lista com 2 DataTables.
		/// </summary>
		[Fact]
		public void OBJReturn_MultiplasTabelas_ListaComDuasTabelas()
		{
			// Arrange
			var tabelaCabecalho = new DataTable("CABECALHO");
			tabelaCabecalho.Columns.Add("VBELN", typeof(string));
			tabelaCabecalho.Rows.Add("0000099999");

			var tabelaItens = new DataTable("ITENS");
			tabelaItens.Columns.Add("MATNR", typeof(string));
			tabelaItens.Columns.Add("KWMENG", typeof(string));
			tabelaItens.Rows.Add("000000000001234567", "10");

			// Act
			var obj = new OBJReturn
			{
				StCode = 200,
				Table = new List<DataTable> { tabelaCabecalho, tabelaItens }
			};

			// Assert
			Assert.Equal(2, obj.Table.Count);
			Assert.Equal("0000099999", obj.Table[0].Rows[0]["VBELN"]);
			Assert.Equal("000000000001234567", obj.Table[1].Rows[0]["MATNR"]);
		}

		#endregion
	}
}
