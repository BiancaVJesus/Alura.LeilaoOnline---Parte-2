using Microsoft.VisualBasic.FileIO;
using OpenQA.Selenium;
using OpenQA.Selenium.DevTools.V136.Audits;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;

namespace Alura.LeilaoOnline.Selenium.PageObjects
{
    public class NovoLeilaoPO
    {
        private IWebDriver driver;

        private By byInputTitulo;
        private By byInputDescricao;
        private By byInputCategoria;
        private By byInputValorInicial;
        private By byInputImagem;
        private By byInputInicioPregao;
        private By byInputTerminoPregao;
        private By byBotaoSalvar;

        public NovoLeilaoPO(IWebDriver driver)
        {
            this.driver = driver;

            byInputTitulo = By.Id("Titulo");
            byInputDescricao = By.Id("Descricao");
            byInputCategoria = By.Id("Categoria");
            byInputValorInicial = By.Id("ValorInicial");
            byInputImagem = By.Id("ArquivoImagem");
            byInputInicioPregao = By.Id("InicioPregao");
            byInputTerminoPregao = By.Id("TerminoPregao");
            byBotaoSalvar = By.CssSelector("button[type=submit]");
        }

        /// .
        //Select(o => o.Text):

        //.Select() é um método de extensão do LINQ que projeta cada elemento de uma sequência em um novo formulário.
        //o => o.Text é uma expressão lambda que define a transformação a ser aplicada a cada elemento da coleção Options.
        //o representa cada elemento IWebElement na coleção Options.
        //o.Text acessa a propriedade Text do elemento IWebElement, que retorna o texto visível dentro da tag <option>.

       public IEnumerable<string> Categorias
        {
            get

            {
                var elementoCategoria = new SelectElement(driver.FindElement(byInputCategoria));
                //elementoCategoria.FindElements(By.TagName("option"));

                return elementoCategoria.Options.Select(o => o.Text);

            }

        }


        public void Visitar()
        {
            driver.Navigate().GoToUrl("http://localhost:5000/Leiloes/Novo");
        }

        public void PreencheFormulario(
            string titulo,
            string descricao,
            string categoria,
            double valor,
            string imagem,
            DateTime inicio,
            DateTime termino
        )
        {
            var js = (IJavaScriptExecutor)driver;

            driver.FindElement(byInputTitulo).SendKeys(titulo);
            driver.FindElement(byInputDescricao).SendKeys(descricao);
            js.ExecuteScript(@"
                var select = document.getElementById('Categoria');
                select.value = arguments[0];
                M.FormSelect.init(select); // Inicializa Materialize
                select.dispatchEvent(new Event('change'));
            ", categoria);
            driver.FindElement(byInputValorInicial).SendKeys(valor.ToString());
            js.ExecuteScript($"document.getElementById('InicioPregao').value = '{inicio:dd/MM/yyyy}';");
            js.ExecuteScript($"document.getElementById('TerminoPregao').value = '{termino:dd/MM/yyyy}';");
            var inputImagem = driver.FindElement(byInputImagem);
            js.ExecuteScript("arguments[0].style.display='block';", inputImagem);
            js.ExecuteScript("arguments[0].value = '';", inputImagem); // limpa anterior
            inputImagem.SendKeys(imagem);
        }

        public void SubmeteFormulario()
        {
            driver.FindElement(byBotaoSalvar).Click();
        }
    }
}
