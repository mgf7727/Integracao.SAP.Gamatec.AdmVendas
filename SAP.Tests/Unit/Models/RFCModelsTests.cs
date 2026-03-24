using SAP.Model;

namespace SAP.Tests.Unit.Models
{
	/// <summary>
	/// Testes unitários para RFCMap e RFCCampoValor — modelos de mapeamento RFC.
	/// Valida instanciação, atribuição de propriedades e cenários de uso típico.
	/// </summary>
	public class RFCModelsTests
	{
		#region RFCMap

		/// <summary>
		/// Cenário: instanciar RFCMap com valores típicos de mapeamento.
		/// Resultado esperado: todas as propriedades acessíveis e corretas.
		/// </summary>
		[Fact]
		public void RFCMap_Instanciacao_PropriedadesPreenchidas()
		{
			// Act
			var mapa = new RFCMap
			{
				RFCName = "ZSDFV_RFC_GET_CLIENTE",
				TableOrStructure = "T",
				InputOutput = "I",
				TableNameOrStructure = "E_ZSDFV_CLIENTE",
				fieldName = "I_BUKRS",
				fieldRequred = true,
				LenghtZeroLPad = 10
			};

			// Assert
			Assert.Equal("ZSDFV_RFC_GET_CLIENTE", mapa.RFCName);
			Assert.Equal("T", mapa.TableOrStructure);
			Assert.Equal("I", mapa.InputOutput);
			Assert.Equal("E_ZSDFV_CLIENTE", mapa.TableNameOrStructure);
			Assert.Equal("I_BUKRS", mapa.fieldName);
			Assert.True(mapa.fieldRequred);
			Assert.Equal(10, mapa.LenghtZeroLPad);
		}

		/// <summary>
		/// Cenário: instanciar RFCMap sem valores.
		/// Resultado esperado: propriedades string nulas, bool false, int 0.
		/// </summary>
		[Fact]
		public void RFCMap_SemValores_DefaultsCorretos()
		{
			// Act
			var mapa = new RFCMap();

			// Assert
			Assert.Null(mapa.RFCName);
			Assert.Null(mapa.fieldName);
			Assert.False(mapa.fieldRequred);
			Assert.Equal(0, mapa.LenghtZeroLPad);
		}

		/// <summary>
		/// Cenário: diferenciar Table (T) de Structure (S).
		/// Resultado esperado: valores distintos para TableOrStructure.
		/// </summary>
		[Theory]
		[InlineData("T", "Table")]
		[InlineData("S", "Structure")]
		public void RFCMap_TableOrStructure_AceitaTES(string tipo, string descricao)
		{
			// Act
			var mapa = new RFCMap { TableOrStructure = tipo };

			// Assert
			Assert.Equal(tipo, mapa.TableOrStructure);
		}

		/// <summary>
		/// Cenário: diferenciar Input (I) de Output (O).
		/// Resultado esperado: valores distintos para InputOutput.
		/// </summary>
		[Theory]
		[InlineData("I")]
		[InlineData("O")]
		public void RFCMap_InputOutput_AceitaIeO(string direcao)
		{
			// Act
			var mapa = new RFCMap { InputOutput = direcao };

			// Assert
			Assert.Equal(direcao, mapa.InputOutput);
		}

		#endregion

		#region RFCCampoValor

		/// <summary>
		/// Cenário: instanciar RFCCampoValor com dados de um campo de pedido.
		/// Resultado esperado: propriedades acessíveis e corretas.
		/// </summary>
		[Fact]
		public void RFCCampoValor_Instanciacao_PropriedadesCorretas()
		{
			// Act
			var campo = new RFCCampoValor
			{
				RowNumber = "001",
				TableNameOrStructure = "E_ZSDFV_PEDIDO",
				Field = "VBELN",
				Value = "0000054321"
			};

			// Assert
			Assert.Equal("001", campo.RowNumber);
			Assert.Equal("E_ZSDFV_PEDIDO", campo.TableNameOrStructure);
			Assert.Equal("VBELN", campo.Field);
			Assert.Equal("0000054321", campo.Value);
		}

		/// <summary>
		/// Cenário: instanciar RFCCampoValor sem valores.
		/// Resultado esperado: todas as propriedades nulas.
		/// </summary>
		[Fact]
		public void RFCCampoValor_SemValores_PropriedadesNulas()
		{
			// Act
			var campo = new RFCCampoValor();

			// Assert
			Assert.Null(campo.RowNumber);
			Assert.Null(campo.TableNameOrStructure);
			Assert.Null(campo.Field);
			Assert.Null(campo.Value);
		}

		#endregion
	}
}
