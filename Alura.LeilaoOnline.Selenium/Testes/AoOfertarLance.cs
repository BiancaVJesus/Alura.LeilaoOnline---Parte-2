using Alura.LeilaoOnline.Selenium.Fixtures;
using Alura.LeilaoOnline.Selenium.PageObjects;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using Xunit;

namespace Alura.LeilaoOnline.Selenium.Testes
{
    [Collection("Chrome Driver")]
    public class AoOfertarLance
    {
        private IWebDriver driver;

        public AoOfertarLance(TestFixture fixture)
        {
            driver = fixture.Driver;
        }


        [Fact]
        public void DadoLoginInteressadaDeveAtualizarLanceAtual()
        {
            // Arrange
            var loginPO = new LoginPO(driver);
            loginPO.Visitar();
            loginPO.PreencheFormulario("fulano@example.org", "123");
            loginPO.SubmeteFormulario();

            var detalhePO = new DetalheLeilaoPO(driver);
            detalhePO.Visitar(1); // Leilão em andamento

            // Captura o valor atual antes do lance
            var valorAnterior = detalhePO.LanceAtual;

            // Act
            detalhePO.OfertarLance(300);

            // Espera até que o valor do lance atual seja diferente do anterior
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
            wait.Until(drv =>
            {
                var texto = drv.FindElement(By.Id("lanceAtual")).Text;
                var cultura = new System.Globalization.CultureInfo("pt-BR");
                var valorAtual = double.Parse(texto.Replace("R$", "").Trim(), cultura);
                return valorAtual != valorAnterior;
            });

            // Assert
            Assert.Equal(300, detalhePO.LanceAtual);
        }
    }
}
