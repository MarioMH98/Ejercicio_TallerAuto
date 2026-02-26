using OpenQA.Selenium;                      // WebDriver base
using OpenQA.Selenium.Chrome;               // Driver especifico para el navegador Chrome

namespace Ejercicio_TallerAuto
{
    [TestFixture]
    public class PruebaLogin
    {
        private IWebDriver driver;          //WebDriver que controla el navegador
        private string baseURL;             //URL base del sitio bajo prueba

        private By tbxUsername = By.Id("username");                         //Localizador para el campo de nombre de usuario
        private By tbxPassword = By.XPath("//input[@id='password']");       //Localizador para el campo de contraseña
        private By btnSubmit = By.CssSelector("#submit");                   //Localizador para el botón de envío


        [SetUp]
        public void SetupLogin()
        {
            driver = new ChromeDriver();                            //Inicializa el Webdriver para Chrome
            baseURL = "https://practicetestautomation.com/";        //Establece la URL base para las pruebas Login
        }

        [TearDown]
        public void TerDown()
        {
            try
            {
                driver.Dispose();
            }
            catch (Exception ex)
            {

            }

        }

        [Test]
        public void PruebaLoginTest()
        {
            //1. Navega al formulario de login
            driver.Navigate().GoToUrl($"{baseURL}/practice-test-login/");        //Navega a la página de la práctica

            //2. Interactúa con el campo "username"
            driver.FindElement(tbxUsername).Click();                //Hace clic en el campo
            driver.FindElement(tbxUsername).Clear();                //Limpia el contenido actual
            driver.FindElement(tbxUsername).SendKeys("student");    //Ingresa el nombre de usuario

            //3. Interactúa con el campo "password"
            driver.FindElement(tbxPassword).Clear();                    //Limpia el campo de contraseña
            driver.FindElement(tbxPassword).SendKeys("Password123");    //Ingresa la contraesña

            //4. Envía el formulario haciendo clic en el boton
            driver.FindElement(btnSubmit).Click();

            //Thread.Sleep(5000);

            string expecedURL = $"{baseURL}/logged-in-successfully/";   //URL esparada después del login exitoso
            Assert.That(driver.Url.Equals(expecedURL), "El Login no fue exitoso");
        }
    }
}
