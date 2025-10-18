using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace MauiCalculator.ViewModels
{
    public partial class CalculatorViewModel : ObservableObject
    {
        private string _displayText = "0";
        public string DisplayText
        {
            get => _displayText;
            set => SetProperty(ref _displayText, value);
        }

        private bool isResultDisplayed = false;

        public List<string> TrigonometryFunctions { get; } = new List<string> { "sin", "cos", "tan", "csc", "sec", "cot" };

        [ObservableProperty]
        private string selectedTrigFunction;

        partial void OnSelectedTrigFunctionChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                PerformScientificOperationCommand.Execute(value);
                SelectedTrigFunction = null;
            }
        }

        [RelayCommand]
        private void AppendCharacter(string character)
        {
            string[] operators = { "÷", "×", "-", "+", "mod", "^" };

            if (isResultDisplayed)
            {
                if (operators.Contains(character)) { isResultDisplayed = false; }
                else { DisplayText = "0"; isResultDisplayed = false; }
            }

            if (DisplayText == "0" && !operators.Contains(character) && character != ".")
            {
                DisplayText = character;
            }
            else
            {
                DisplayText += character;
            }
        }

        [RelayCommand]
        private void Clear()                       //temizleme
        {
            DisplayText = "0";
            isResultDisplayed = false;
        }

        [RelayCommand]
        private void ClearEntry() => Clear();

        [RelayCommand]
        private void Backspace()                //silme
        {
            if (isResultDisplayed) return;
            if (DisplayText.Length > 1) { DisplayText = DisplayText.Substring(0, DisplayText.Length - 1); }
            else { DisplayText = "0"; }
        }

        [RelayCommand]
        private void CalculatePercentage()                   // %
        {
            try
            {
                if (double.TryParse(DisplayText, NumberStyles.Any, CultureInfo.InvariantCulture, out double currentNumber))
                {
                    DisplayText = (currentNumber / 100.0).ToString(CultureInfo.InvariantCulture);
                    isResultDisplayed = false;
                }
            }
            catch { DisplayText = "Hata"; isResultDisplayed = true; }
        }

        [RelayCommand]
        private void Negate()                         // negatifini alma
        {
            if (DisplayText != "0")
            {
                if (DisplayText.StartsWith("-")) DisplayText = DisplayText.Substring(1);
                else DisplayText = "-" + DisplayText;
            }
        }

        [RelayCommand]
        private void CalculateReciprocal()           // çarpmaya göre ters 1/x
        {
            try
            {
                if (double.TryParse(DisplayText, NumberStyles.Any, CultureInfo.InvariantCulture, out double currentNumber))
                {
                    if (currentNumber == 0) { DisplayText = "Sıfıra bölünemez"; isResultDisplayed = true; }
                    else { DisplayText = (1.0 / currentNumber).ToString(CultureInfo.InvariantCulture); isResultDisplayed = true; }
                }
            }
            catch { DisplayText = "Hata"; isResultDisplayed = true; }
        }

        private string ProcessPowerOperations(string expression)         // ^ operatörünü ayırıyor
        {
            while (expression.Contains("^"))
            {
                var parts = expression.Split('^');
                string leftPart = parts[0];
                string rightPart = parts[1];
                string baseNumberStr = leftPart.Split(new[] { '+', '-', '*', '/' }, StringSplitOptions.RemoveEmptyEntries).Last();
                string exponentNumberStr = rightPart.Split(new[] { '+', '-', '*', '/' }, StringSplitOptions.RemoveEmptyEntries).First();

                double baseNumber = double.Parse(baseNumberStr, CultureInfo.InvariantCulture);
                double exponentNumber = double.Parse(exponentNumberStr, CultureInfo.InvariantCulture);

                double result = Math.Pow(baseNumber, exponentNumber);
                expression = expression.Replace($"{baseNumberStr}^{exponentNumberStr}", result.ToString(CultureInfo.InvariantCulture));
            }
            return expression;
        }

        [RelayCommand]
        private void Calculate()
        {
            try
            {
                string expressionString = DisplayText.Trim().Replace(",", ".");

                if (expressionString == "0÷0" || expressionString == "0/0")
                {
                    DisplayText = "Sıfıra bölünemez";                // 0  a bölünme hatası
                    isResultDisplayed = true;
                    return;
                }

                expressionString = ProcessPowerOperations(expressionString);

                expressionString = expressionString
                                    .Replace("×", "*")                   // bilgisayar diline çeviriyor
                                    .Replace("÷", "/")
                                    .Replace("mod", "%");

                if ("*%/+-".Any(c => expressionString.EndsWith(c.ToString())))
                {
                    expressionString = expressionString.Substring(0, expressionString.Length - 1);
                }

                if (string.IsNullOrEmpty(expressionString)) return;

                var resultObject = new DataTable().Compute(expressionString, "");

                if (resultObject is double resultDouble && double.IsInfinity(resultDouble))
                {
                    DisplayText = "Sıfıra bölünemez";
                }
                else
                {
                    DisplayText = resultObject.ToString();
                }
                isResultDisplayed = true;
            }
            catch { DisplayText = "Hatalı işlem"; isResultDisplayed = true; }
        }

        private double Factorial(int n)
        {
            if (n < 0) return double.NaN;
            if (n == 0) return 1;
            double result = 1;
            for (int i = 1; i <= n; i++) { result *= i; }
            return result;
        }

        [RelayCommand]
        private void PerformScientificOperation(string operation)
        {
            try
            {
                if (!double.TryParse(DisplayText, NumberStyles.Any, CultureInfo.InvariantCulture, out double currentNumber))
                {
                    DisplayText = "Hatalı Değer"; isResultDisplayed = true; return;
                }

                double result = 0;
                bool isSpecialAngle = false;

                if (currentNumber % 90 == 0)
                {
                    isSpecialAngle = true;
                    int quadrantKey = ((int)Math.Round(currentNumber / 90)) % 4;
                    quadrantKey = quadrantKey < 0 ? quadrantKey + 4 : quadrantKey;

                    switch (operation)
                    {
                        case "sin":
                            if (quadrantKey == 0 || quadrantKey == 2) result = 0;
                            else if (quadrantKey == 1) result = 1;
                            else result = -1;
                            break;
                        case "cos":
                            if (quadrantKey == 1 || quadrantKey == 3) result = 0;
                            else if (quadrantKey == 0) result = 1;
                            else result = -1;
                            break;
                        case "tan":
                            if (quadrantKey == 0 || quadrantKey == 2) result = 0;
                            else { DisplayText = "Sıfıra bölünemez"; isResultDisplayed = true; return; }
                            break;
                        case "csc":
                            if (quadrantKey == 1) result = 1;
                            else if (quadrantKey == 3) result = -1;
                            else { DisplayText = "Sıfıra bölünemez"; isResultDisplayed = true; return; }
                            break;
                        case "sec":
                            if (quadrantKey == 0) result = 1;
                            else if (quadrantKey == 2) result = -1;
                            else { DisplayText = "Sıfıra bölünemez"; isResultDisplayed = true; return; }
                            break;
                        case "cot":
                            if (quadrantKey == 1 || quadrantKey == 3) result = 0;
                            else { DisplayText = "Sıfıra bölünemez"; isResultDisplayed = true; return; }
                            break;
                        default:
                            isSpecialAngle = false;
                            break;
                    }
                }

                if (!isSpecialAngle)
                {
                    double radians = currentNumber * Math.PI / 180.0;
                    switch (operation)
                    {
                        case "sqrt": result = Math.Sqrt(currentNumber); break;
                        case "x²": result = Math.Pow(currentNumber, 2); break;
                        case "sin": result = Math.Sin(radians); break;
                        case "cos": result = Math.Cos(radians); break;
                        case "tan": result = Math.Tan(radians); break;
                        case "csc": result = 1.0 / Math.Sin(radians); break;
                        case "sec": result = 1.0 / Math.Cos(radians); break;
                        case "cot": result = 1.0 / Math.Tan(radians); break;
                        case "|x|": result = Math.Abs(currentNumber); break;
                        case "n!":
                            if (currentNumber % 1 != 0 || currentNumber < 0) { result = double.NaN; break; }
                            result = Factorial(Convert.ToInt32(currentNumber));
                            break;
                        case "10^x": result = Math.Pow(10, currentNumber); break;
                        case "log": result = Math.Log10(currentNumber); break;
                        case "ln": result = Math.Log(currentNumber); break;
                        case "exp": DisplayText += "E+"; isResultDisplayed = false; return;
                    }
                }

                // DEĞİŞİKLİK: Infinity ve NaN durumları ayrı ayrı ele alındı.
                if (double.IsInfinity(result))
                {
                    DisplayText = "Sıfıra bölünemez";
                }
                else if (double.IsNaN(result))
                {
                    // sqrt(-1) gibi durumlar için "Tanımsız" daha doğru.
                    DisplayText = "Tanımsız";
                }
                else
                {
                    DisplayText = result.ToString(CultureInfo.InvariantCulture);
                }
                isResultDisplayed = true;
            }
            catch { DisplayText = "Hata"; isResultDisplayed = true; }
        }

        [RelayCommand]
        private void InsertConstant(string constant)
        {
            string valueToDisplay = string.Empty;
            switch (constant)
            {
                case "π": valueToDisplay = Math.PI.ToString(CultureInfo.InvariantCulture); break;
                case "e": valueToDisplay = Math.E.ToString(CultureInfo.InvariantCulture); break;
            }

            if (DisplayText == "0" || isResultDisplayed)
            {
                DisplayText = valueToDisplay;
            }
            else { DisplayText += valueToDisplay; }
            isResultDisplayed = false;
        }
    }
}