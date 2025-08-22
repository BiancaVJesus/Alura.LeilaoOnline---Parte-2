using Alura.LeilaoOnline.Selenium.Fixtures;
using Alura.LeilaoOnline.Selenium.PageObjects;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Input;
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
    public class AoEfetuarRegistro
    {

        private IWebDriver driver;

        public AoEfetuarRegistro(TestFixture fixture)
        {
            driver = fixture.Driver;
        }


        [Fact]
        public void DadoInfosValidasDeveIrParaPaginaDeAgradecimento()
        {
            //arrange
            driver.Navigate().GoToUrl("http://localhost:5000");

            var inputNome = driver.FindElement(By.Id("Nome"));
            var inputEmail = driver.FindElement(By.Id("Email"));
            var inputPassword = driver.FindElement(By.Id("Password"));
            var inputConfirmaSenha = driver.FindElement(By.Id("ConfirmPassword"));
            var botaoRegistro = driver.FindElement(By.Id("btnRegistro"));

            inputNome.SendKeys("Laís Carvalho");
            inputEmail.SendKeys("laiscarvalho34@email.com");
            inputPassword.SendKeys("carvalholaisss55");
            inputConfirmaSenha.SendKeys("carvalholaisss55");

            //act
            botaoRegistro.Click();

            //assert
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            IWebElement mensagemDeAgradecimento = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.XPath("//*[contains(text(), 'Obrigado')]")));
        }


        [Theory]
        //nome vazio
        [InlineData("", "bianca34@email.com", "biancaaaa55", "carvalhobiancaa55")]
        //email vazio
        [InlineData("Laís Carvalho", "", "carvalholaisss55", "carvalholaisss55")]
        //email invalido
        [InlineData("Laís Carvalho", "lais", "carvalholaisss55", "carvalholaisss55")]
        //senha vazia
        [InlineData("Laís Carvalho", "laiscarvalho34@email.com", "", "carvalholaisss55")]
        //confirmacao de senha invalida
        [InlineData("Laís Carvalho", "laiscarvalho34@email.com", "carvalholaisss55", "123")]
        //confirmacao de senha vazia
        [InlineData("Laís Carvalho", "laiscarvalho34@email.com", "carvalholaisss55", "")]
        public void DadoInfosInvalidasDeveContinuarnaHome(
            string nome,
            string email,
            string senha,
            string confirmaSenha)
        {
            //arrange
            driver.Navigate().GoToUrl("http://localhost:5000");

            var inputNome = driver.FindElement(By.Id("Nome"));
            var inputEmail = driver.FindElement(By.Id("Email"));
            var inputPassword = driver.FindElement(By.Id("Password"));
            var inputConfirmaSenha = driver.FindElement(By.Id("ConfirmPassword"));
            var botaoRegistro = driver.FindElement(By.Id("btnRegistro"));

            inputNome.SendKeys(nome);
            inputEmail.SendKeys(email);
            inputPassword.SendKeys(senha);
            inputConfirmaSenha.SendKeys(confirmaSenha);

            //act

            botaoRegistro.Click();

            //assert
            //WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            //IWebElement mensagemDeAgradecimento = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.XPath("//*[contains(text(), 'Obrigado')]")));
            Assert.Contains("section-registro", driver.PageSource);

        }

        [Fact]
        public void DadoNomeEmBrancoDeveMostrarMensagemDeErro()
        {
            //arrange
            driver.Navigate().GoToUrl("http://localhost:5000");

            var botaoRegistro = driver.FindElement(By.Id("btnRegistro"));

            //act

            botaoRegistro.Click();

            //assert "The Nome field is required."
            IWebElement elemento = driver.FindElement(By.CssSelector("span.msg-erro[data-valmsg-for=Nome]"));
            Assert.Equal("The Nome field is required.", elemento.Text);

        }

        [Fact]
        public void DadoEmailInvalidooDeveMostrarMensagemDeErro()
        {
            //arrange
            var registroPO = new RegistroPO(driver);
            registroPO.Visitar();

            registroPO.PreencheFormulario(nome: "Lais Carvalho", email: "lais", senha: "", confirmaSenha: "");

            //email
            var inputEmail = driver.FindElement(By.Id("Email"));
            inputEmail.SendKeys("lais");

            var botaoRegistro = driver.FindElement(By.Id("btnRegistro"));

            //act
            registroPO.SubmeteFormulario();
            botaoRegistro.Click();

            //assert 
            Assert.Equal("Please enter a valid email address.", registroPO.EmailMensagemErro);

        }
    }
}
