using SAP.Model;
using SAP.Model.PEDIDO;

namespace SAP.Tests.Unit.Models
{
	/// <summary>
	/// Testes unitários para os modelos de domínio SAP — DTOs de cliente,
	/// produto, duplicata, faturamento, pedido (GET/PUT/DEL) e pedidos pendentes.
	/// Valida instanciação e atribuição das propriedades principais.
	/// </summary>
	public class SAPDomainModelTests
	{
		#region MODEL_ZSDFV_RFC_GET_CLIENTE

		/// <summary>
		/// Cenário: instanciar modelo de cliente com campos principais.
		/// Resultado esperado: propriedades acessíveis e corretas.
		/// </summary>
		[Fact]
		public void ModelCliente_Instanciacao_CamposPrincipaisCorretos()
		{
			// Act
			var cliente = new MODEL_ZSDFV_RFC_GET_CLIENTE
			{
				KUNNR = "0000012345",
				NOME = "Eternit S.A.",
				CNPJ_CPF = "12345678000190",
				BUKRS = "BM20",
				VKORG = "1000",
				REGIO = "SP",
				ORT01 = "São Paulo",
				PSTLZ = "01310100",
				KLIMK = "500000.00",
				LIMITECREDITO = "250000.00"
			};

			// Assert
			Assert.Equal("0000012345", cliente.KUNNR);
			Assert.Equal("Eternit S.A.", cliente.NOME);
			Assert.Equal("12345678000190", cliente.CNPJ_CPF);
			Assert.Equal("BM20", cliente.BUKRS);
			Assert.Equal("SP", cliente.REGIO);
		}

		/// <summary>
		/// Cenário: modelo de cliente possui todas as 30 propriedades acessíveis.
		/// Resultado esperado: nenhuma exceção ao atribuir null.
		/// </summary>
		[Fact]
		public void ModelCliente_TodasPropriedades_SaoAcessiveis()
		{
			// Act
			var cliente = new MODEL_ZSDFV_RFC_GET_CLIENTE();

			// Assert — todas as propriedades devem ser null por padrão
			Assert.Null(cliente.KUNNR);
			Assert.Null(cliente.NOME);
			Assert.Null(cliente.CNPJ_CPF);
			Assert.Null(cliente.SORTL);
			Assert.Null(cliente.SMTP_ADDR);
			Assert.Null(cliente.SMTP_SRCH);
			Assert.Null(cliente.TELF1);
			Assert.Null(cliente.TELFX);
			Assert.Null(cliente.VTWEG);
			Assert.Null(cliente.XSUBT);
		}

		#endregion

		#region MODEL_ZSDFV_RFC_GET_PRODUTO

		/// <summary>
		/// Cenário: instanciar modelo de produto com campos principais.
		/// Resultado esperado: propriedades acessíveis e corretas.
		/// </summary>
		[Fact]
		public void ModelProduto_Instanciacao_CamposPrincipaisCorretos()
		{
			// Act
			var produto = new MODEL_ZSDFV_RFC_GET_PRODUTO
			{
				MATNR = "000000000001234567",
				MAKTX = "Telha Eternit 6mm",
				EAN11 = "7891234567890",
				WERKS = "1010",
				BUKRS = "BM20",
				MEINS = "PC",
				LABST = "1500",
				BRGEW = "25.500",
				NTGEW = "24.000",
				MTART = "FERT"
			};

			// Assert
			Assert.Equal("000000000001234567", produto.MATNR);
			Assert.Equal("Telha Eternit 6mm", produto.MAKTX);
			Assert.Equal("PC", produto.MEINS);
			Assert.Equal("FERT", produto.MTART);
		}

		/// <summary>
		/// Cenário: modelo de produto sem valores definidos.
		/// Resultado esperado: todas as propriedades nulas.
		/// </summary>
		[Fact]
		public void ModelProduto_SemValores_PropriedadesNulas()
		{
			// Act
			var produto = new MODEL_ZSDFV_RFC_GET_PRODUTO();

			// Assert
			Assert.Null(produto.MATNR);
			Assert.Null(produto.MAKTX);
			Assert.Null(produto.VALORCUSTO);
			Assert.Null(produto.LGORT);
		}

		#endregion

		#region MODEL_ZSDFV_RFC_GET_DUPLICATA

		/// <summary>
		/// Cenário: instanciar modelo de duplicata com dados financeiros.
		/// Resultado esperado: propriedades acessíveis e corretas.
		/// </summary>
		[Fact]
		public void ModelDuplicata_Instanciacao_CamposFinanceirosCorretos()
		{
			// Act
			var duplicata = new MODEL_ZSDFV_RFC_GET_DUPLICATA
			{
				BUKRS = "BM20",
				BELNR = "0100000001",
				KUNNR = "0000012345",
				DMBTR = "15000.50",
				VR_TOTAL_TITULO = "15000.50",
				BLDAT = "10/07/2025",
				ZFBDT = "10/08/2025"
			};

			// Assert
			Assert.Equal("BM20", duplicata.BUKRS);
			Assert.Equal("0100000001", duplicata.BELNR);
			Assert.Equal("15000.50", duplicata.DMBTR);
			Assert.Equal("15000.50", duplicata.VR_TOTAL_TITULO);
		}

		#endregion

		#region MODEL_ZSDFV_RFC_FATURAMENTO

		/// <summary>
		/// Cenário: instanciar modelo de faturamento com campos fiscais.
		/// Resultado esperado: propriedades de impostos acessíveis.
		/// </summary>
		[Fact]
		public void ModelFaturamento_Instanciacao_CamposFiscaisCorretos()
		{
			// Act
			var faturamento = new MODEL_ZSDFV_RFC_FATURAMENTO
			{
				BUKRS = "BM20",
				NFENUM = "000123456",
				NFTOT = "50000.00",
				IPI = "5000.00",
				ICMS = "9000.00",
				ST = "2500.00",
				PIS = "825.00",
				COFINS = "3800.00",
				FKART = "F2",
				ERDAT_DE = "01/01/2025",
				ERDAT_ATE = "31/12/2025"
			};

			// Assert
			Assert.Equal("000123456", faturamento.NFENUM);
			Assert.Equal("50000.00", faturamento.NFTOT);
			Assert.Equal("5000.00", faturamento.IPI);
			Assert.Equal("9000.00", faturamento.ICMS);
			Assert.Equal("F2", faturamento.FKART);
		}

		#endregion

		#region MODEL_ZSDFV_RFC_GET_PEDIDO

		/// <summary>
		/// Cenário: instanciar modelo de consulta de pedido com campos de status.
		/// Resultado esperado: campos de status acessíveis.
		/// </summary>
		[Fact]
		public void ModelGetPedido_Instanciacao_CamposStatusCorretos()
		{
			// Act
			var pedido = new MODEL_ZSDFV_RFC_GET_PEDIDO
			{
				VBELN = "0000054321",
				IHREZ = "GAM-2025-001",
				KUNNR = "0000012345",
				AUART = "ZOR1",
				GBSTK = "C",
				DESC_GBSTK = "Concluído",
				CMGST = "A",
				DESC_CMGST = "Aprovado",
				LIFSK = "",
				DESC_LIFSK = ""
			};

			// Assert
			Assert.Equal("0000054321", pedido.VBELN);
			Assert.Equal("GAM-2025-001", pedido.IHREZ);
			Assert.Equal("C", pedido.GBSTK);
			Assert.Equal("Concluído", pedido.DESC_GBSTK);
			Assert.Equal("A", pedido.CMGST);
		}

		#endregion

		#region MODEL_ZSDFV_RFC_PUT_PEDIDO_CABECALHO

		/// <summary>
		/// Cenário: instanciar modelo de criação de pedido (cabeçalho).
		/// Resultado esperado: campos comerciais acessíveis.
		/// </summary>
		[Fact]
		public void ModelPutPedidoCabecalho_Instanciacao_CamposComerciais()
		{
			// Act
			var cabecalho = new MODEL_ZSDFV_RFC_PUT_PEDIDO_CABECALHO
			{
				IHREZ = "GAM-2025-002",
				KUNNR = "0000012345",
				WERKS = "1010",
				AUART = "ZOR1",
				VTWEG = "10",
				VKORG = "1000",
				SPART = "10",
				ZTERM = "Z001",
				VDATU = "15/08/2025",
				AUTLF = "S"
			};

			// Assert
			Assert.Equal("GAM-2025-002", cabecalho.IHREZ);
			Assert.Equal("0000012345", cabecalho.KUNNR);
			Assert.Equal("ZOR1", cabecalho.AUART);
			Assert.Equal("S", cabecalho.AUTLF);
		}

		#endregion

		#region MODEL_ZSDFV_RFC_DEL_PEDIDO

		/// <summary>
		/// Cenário: instanciar modelo de exclusão de pedido.
		/// Resultado esperado: VBELN acessível (campo chave para exclusão).
		/// </summary>
		[Fact]
		public void ModelDelPedido_Instanciacao_VBELNPreenchido()
		{
			// Act
			var pedido = new MODEL_ZSDFV_RFC_DEL_PEDIDO
			{
				VBELN = "0000054321",
				IHREZ = "GAM-2025-001"
			};

			// Assert
			Assert.Equal("0000054321", pedido.VBELN);
			Assert.Equal("GAM-2025-001", pedido.IHREZ);
		}

		#endregion

		#region MODEL_ZSDFV_RFC_GET_PED_PEN_FATURADO

		/// <summary>
		/// Cenário: instanciar modelo de pedidos pendentes faturados.
		/// Resultado esperado: campos de saldo acessíveis.
		/// </summary>
		[Fact]
		public void ModelPedPenFaturado_Instanciacao_CamposSaldoCorretos()
		{
			// Act
			var pendente = new MODEL_ZSDFV_RFC_GET_PED_PEN_FATURADO
			{
				VBELN = "0000054321",
				IHREZ = "GAM-2025-001",
				MATNR = "000000000001234567",
				KWMENG = "100",
				FKIMG = "50",
				NTGEW = "1200.000",
				BRGEW = "1250.000",
				GBSTK = "B",
				DESC_GBSTK = "Parcialmente processado"
			};

			// Assert
			Assert.Equal("100", pendente.KWMENG);
			Assert.Equal("50", pendente.FKIMG);
			Assert.Equal("B", pendente.GBSTK);
			Assert.Equal("Parcialmente processado", pendente.DESC_GBSTK);
		}

		#endregion
	}
}
