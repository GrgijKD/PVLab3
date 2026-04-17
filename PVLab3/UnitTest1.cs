using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using Xunit;

namespace PVLab3
{
    public class WebFormTests : IDisposable
    {
        private readonly IWebDriver _driver;

        public WebFormTests()
        {
            // Setup перед тестами
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("https://www.selenium.dev/selenium/web/web-form.html");
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        }

        [Fact]
        public void Test_SubmitTextAndCheckMessage()
        {
            // Текстове введення та кнопка
            var textInput = _driver.FindElement(By.Name("my-text"));
            var submitButton = _driver.FindElement(By.CssSelector("button"));

            textInput.SendKeys("Test");
            submitButton.Click();

            var message = _driver.FindElement(By.Id("message")).Text;
            Assert.Equal("Received!", message);
        }

        [Fact]
        public void Test_CheckboxAndRadioSelection()
        {
            // Чекбокс та Радіо-кнопка
            var checkbox = _driver.FindElement(By.Id("my-check-2"));
            var radio = _driver.FindElement(By.Id("my-radio-2"));

            if (checkbox.Selected) checkbox.Click();
            radio.Click();

            Assert.False(checkbox.Selected);
            Assert.True(radio.Selected);
        }

        [Fact]
        public void Test_DropdownAndRange()
        {
            // Випадаючий список та Range
            var selectElement = _driver.FindElement(By.Name("my-select"));
            var rangeInput = _driver.FindElement(By.Name("my-range"));

            // Вибір у Dropdown
            var select = new SelectElement(selectElement);
            select.SelectByText("Two");

            // Зміна повзунка клавішею
            rangeInput.SendKeys(Keys.ArrowRight);

            Assert.Equal("2", select.SelectedOption.GetAttribute("value"));
            Assert.Equal("6", rangeInput.GetAttribute("value")); // 5 + 1 крок
        }

        public void Dispose()
        {
            _driver?.Quit();
            _driver?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}