using Alura.LeilaoOnline.Selenium.Fixtures;
using Alura.LeilaoOnline.Selenium.PageObjects;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Alura.LeilaoOnline.Selenium.Testes
{
    [Collection("Chrome Driver")]
    public class AoFiltrarLeiloes
    {
        private IWebDriver driver;

    public AoFiltrarLeiloes(TestFixture fixture)
        {
            driver = fixture.Driver;
        }


        [Fact]
        public void DadoLoginInteressadoDeveMostrarPainelResultado() 
        {
            //arrange
            new LoginPO(driver)
            .EfetuarLoginComCredenciais("fulano@example.org", "123");
            
            var DashboardInteressadaPO = new DashboardInteressadaPO(driver);

            //act

            DashboardInteressadaPO.Filtro.PesquisarLeiloes (
                new List<string> { "Arte", "Coleções" },
                "", 
                true);


            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.PageSource.Contains("Resultado da pesquisa"));

            //assert

            Assert.Contains("Resultado da pesquisa", driver.PageSource);

        }



    }
}

