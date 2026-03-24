using SAP.Model;
using System.ComponentModel.DataAnnotations;
using static SAP.Model.Users;

namespace SAP.Tests.Unit.Models
{
	/// <summary>
	/// Testes unitários para LogApi e Users.User — modelos de infraestrutura.
	/// Valida instanciação, DataAnnotations e valores padrão.
	/// </summary>
	public class InfraModelTests
	{
		#region LogApi

		/// <summary>
		/// Cenário: instanciar LogApi com todos os campos preenchidos.
		/// Resultado esperado: propriedades acessíveis e corretas.
		/// </summary>
		[Fact]
		public void LogApi_Instanciacao_PropriedadesCorretas()
		{
			// Arrange
			var dataLog = new DateTime(2025, 7, 10, 14, 30, 0);

			// Act
			var log = new LogApi
			{
				LogId = 1,
				Date = dataLog,
				ApiToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
				ApiName = "RFC_400_ConsultaCliente",
				ApiAction = "POST",
				AppFilter = "BUKRS=BM20,KUNNR=0000012345",
				AppReturnRegisterNumber = "5",
				UserName = "sistema_gamatec"
			};

			// Assert
			Assert.Equal(1, log.LogId);
			Assert.Equal(dataLog, log.Date);
			Assert.Equal("RFC_400_ConsultaCliente", log.ApiName);
			Assert.Equal("POST", log.ApiAction);
			Assert.Equal("5", log.AppReturnRegisterNumber);
			Assert.Equal("sistema_gamatec", log.UserName);
		}

		/// <summary>
		/// Cenário: instanciar LogApi sem valores.
		/// Resultado esperado: strings nulas, LogId=0, Date=default.
		/// </summary>
		[Fact]
		public void LogApi_SemValores_DefaultsCorretos()
		{
			// Act
			var log = new LogApi();

			// Assert
			Assert.Equal(0, log.LogId);
			Assert.Equal(default(DateTime), log.Date);
			Assert.Null(log.ApiToken);
			Assert.Null(log.ApiName);
		}

		#endregion

		#region Users.User

		/// <summary>
		/// Cenário: instanciar User com credenciais válidas.
		/// Resultado esperado: propriedades preenchidas.
		/// </summary>
		[Fact]
		public void User_Instanciacao_PropriedadesCorretas()
		{
			// Act
			var user = new User
			{
				UserID = 1,
				UserName = "admin",
				Password = "senha_segura",
				Email = "admin@eternit.com.br"
			};

			// Assert
			Assert.Equal(1, user.UserID);
			Assert.Equal("admin", user.UserName);
			Assert.Equal("senha_segura", user.Password);
			Assert.Equal("admin@eternit.com.br", user.Email);
		}

		/// <summary>
		/// Cenário: User sem UserID (campo opcional).
		/// Resultado esperado: UserID é null.
		/// </summary>
		[Fact]
		public void User_SemUserID_UserIDNulo()
		{
			// Act
			var user = new User
			{
				UserName = "sistema",
				Password = "123456"
			};

			// Assert
			Assert.Null(user.UserID);
		}

		/// <summary>
		/// Cenário: User sem Email (campo opcional).
		/// Resultado esperado: Email é null.
		/// </summary>
		[Fact]
		public void User_SemEmail_EmailNulo()
		{
			// Act
			var user = new User
			{
				UserName = "sistema",
				Password = "123456"
			};

			// Assert
			Assert.Null(user.Email);
		}

		/// <summary>
		/// Cenário: validar DataAnnotation [Required] em UserName.
		/// Resultado esperado: validação falha quando UserName está vazio.
		/// </summary>
		[Fact]
		public void User_UserNameVazio_FalhaValidacaoRequired()
		{
			// Arrange
			var user = new User
			{
				UserName = "",
				Password = "senha_segura"
			};
			var contexto = new ValidationContext(user);
			var resultados = new List<ValidationResult>();

			// Act
			var valido = Validator.TryValidateObject(user, contexto, resultados, true);

			// Assert
			Assert.False(valido);
			Assert.Contains(resultados, r => r.MemberNames.Contains("UserName"));
		}

		/// <summary>
		/// Cenário: validar DataAnnotation [Required] em Password.
		/// Resultado esperado: validação falha quando Password está vazio.
		/// </summary>
		[Fact]
		public void User_PasswordVazio_FalhaValidacaoRequired()
		{
			// Arrange
			var user = new User
			{
				UserName = "admin",
				Password = ""
			};
			var contexto = new ValidationContext(user);
			var resultados = new List<ValidationResult>();

			// Act
			var valido = Validator.TryValidateObject(user, contexto, resultados, true);

			// Assert
			Assert.False(valido);
			Assert.Contains(resultados, r => r.MemberNames.Contains("Password"));
		}

		/// <summary>
		/// Cenário: validar que User válido passa na validação.
		/// Resultado esperado: sem erros de validação.
		/// </summary>
		[Fact]
		public void User_Valido_PassaValidacao()
		{
			// Arrange
			var user = new User
			{
				UserName = "admin",
				Password = "senha_segura"
			};
			var contexto = new ValidationContext(user);
			var resultados = new List<ValidationResult>();

			// Act
			var valido = Validator.TryValidateObject(user, contexto, resultados, true);

			// Assert
			Assert.True(valido);
			Assert.Empty(resultados);
		}

		#endregion

		#region AppSettings

		/// <summary>
		/// Cenário: instanciar AppSettings com SecurityKey.
		/// Resultado esperado: propriedade acessível.
		/// </summary>
		[Fact]
		public void AppSettings_Instanciacao_SecurityKeyPreenchida()
		{
			// Act
			var settings = new SAPERPConnect.AppSettings
			{
				SecurityKey = "chave_secreta_jwt_256bits"
			};

			// Assert
			Assert.Equal("chave_secreta_jwt_256bits", settings.SecurityKey);
		}

		#endregion
	}
}
