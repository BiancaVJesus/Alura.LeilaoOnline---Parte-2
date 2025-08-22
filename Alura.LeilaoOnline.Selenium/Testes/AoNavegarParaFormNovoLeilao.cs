using Alura.LeilaoOnline.Selenium.Fixtures;
using Alura.LeilaoOnline.Selenium.PageObjects;
using OpenQA.Selenium;
using System;
using System.Linq;
using Xunit;


namespace Alura.LeilaoOnline.Selenium.Testes
{

    [Collection("Chrome Driver")]
    public class AoNavegarParaFormNovoLeilao
    {
        private IWebDriver driver;

        public AoNavegarParaFormNovoLeilao(TestFixture fixture)

        {
            driver = fixture.Driver;
        }

        [Fact]

        //por esse teste eu consigo ver a quantidade de opcoes em categorias que aparece e nao o que aparece exatamente. É importante pois eu consigo testar a quantidade também!

        public void DadoLoginAdmDeveMostrarTresCategorias()
        {
            //arrange

            var loginPO = new LoginPO(driver);

            loginPO.Visitar();
            loginPO.PreencheFormulario("admin@example.org", "123");
            loginPO.SubmeteFormulario();

            var novoLeilaoPO = new NovoLeilaoPO(driver);

            novoLeilaoPO.Visitar();


            //act

            novoLeilaoPO.SubmeteFormulario();

            Console.WriteLine(driver.Url);
            Console.WriteLine(driver.PageSource);


            //assert

            Assert.Equal(3, novoLeilaoPO.Categorias.Count());

        }

    }
}
