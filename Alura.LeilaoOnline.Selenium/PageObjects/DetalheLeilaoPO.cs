using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alura.LeilaoOnline.Selenium.PageObjects
{
    public class DetalheLeilaoPO
    {
        private IWebDriver driver;
        private By byInputValor;
        private By byBotaoOfertar;
        private By byLanceAtual;

        public DetalheLeilaoPO(IWebDriver driver)
        {
            this.driver = driver;
            byInputValor = By.Id("Valor");
            byBotaoOfertar = By.Id("btnDarLance");
            byLanceAtual = By.Id("lanceAtual");
        }


        public double LanceAtual
        {
            get
            {
                var texto = driver.FindElement(byLanceAtual).Text;
                var cultura = new System.Globalization.CultureInfo("pt-BR");
                var valor = double.Parse(texto.Replace("R$", "").Trim(), cultura);
                return valor;
            }
        }




        public void Visitar(int idLeilao)
        {
            driver.Navigate().GoToUrl($"http://localhost:5000/Home/Detalhes/{idLeilao}");
        }

        public void OfertarLance(double valor)
        {
            var campo = driver.FindElement(byInputValor);
            campo.Clear();
            campo.SendKeys(valor.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
            driver.FindElement(byBotaoOfertar).Click();
        }

    }
}
