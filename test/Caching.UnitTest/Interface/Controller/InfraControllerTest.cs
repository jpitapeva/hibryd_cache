using Caching.WebApi.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Caching.UnitTest.Interface.Controller
{
    public class InfraControllerTests
    {
        [Fact(DisplayName = "DADO uma requisição de health check QUANDO o sistema está disponível ENTÃO deve retornar Ok")]
        [Trait("Controller", "Infra")]
        public void Get_SistemaDisponivel_RetornaOk()
        {
            // Arrange
            var controller = new InfraController();

            // Act
            var response = controller.Get();

            // Assert
            response.Should().BeOfType<OkResult>();
        }
    }
}