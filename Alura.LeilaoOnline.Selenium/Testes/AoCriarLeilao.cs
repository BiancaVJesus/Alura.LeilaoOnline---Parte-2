using Alura.LeilaoOnline.Selenium.Fixtures;
using Alura.LeilaoOnline.Selenium.PageObjects;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V136.Network;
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
    public class AoCriarLeilao
    {
        private IWebDriver driver;

        public AoCriarLeilao(TestFixture fixture)

        {
            driver = fixture.Driver;
        }

      [Fact]
      public void DadoLoginAdminEInfoValidasDeveCadastrarLeilao()
        {

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            //arrange

            var loginPO = new LoginPO(driver);

            loginPO.Visitar();
            loginPO.PreencheFormulario("admin@example.org", "123");
            loginPO.SubmeteFormulario();

            var novoLeilaoPO = new NovoLeilaoPO(driver);

            novoLeilaoPO.Visitar();

            novoLeilaoPO.PreencheFormulario(

                "Leilão de Coleção 1", 
                "Leilão de carros e motos dos anos 1900", 
                "Automóveis",
                 4000, 
                 "C:\\Users\\bianca.jesus\\Downloads\\Chave versus Canivete Suíço Digital.png", 
                 DateTime.Now.AddDays(20), 
                 DateTime.Now.AddDays(40)

             );

            //act
            novoLeilaoPO.SubmeteFormulario();

            Console.WriteLine(driver.Url);
            Console.WriteLine(driver.PageSource);


            //assert
            Assert.Contains("Leilões cadastrados no sistema", driver.PageSource);

        }

    }
}
