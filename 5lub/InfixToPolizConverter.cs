using System;
using System.Collections.Generic;
using System.Text;

namespace PolizLab
{
    public static class InfixToPolizConverter
    {
        private static int GetPriority(string operation)
        {
            switch (operation)
            {
                case "(": return 0;
                case ")": return 1;
                case "+": return 2;
                case "-": return 2;
                case "*": return 3;
                case "/": return 3;
                default: return -1;
            }
        }

        /// Проверка, является ли токен оператором
        private static bool IsOperator(string token)
        {
            return token == "+" || token == "-" || token == "*" || token == "/";
        }

        /// Проверка, является ли токен числом
        private static bool IsNumber(string token)
        {
            return int.TryParse(token, out _);
        }

    /// Разбиение входной строки на лексемы (токены)
        private static List<string> Tokenize(string expression)
        {
            List<string> tokens = new List<string>();
            StringBuilder currentNumber = new StringBuilder();

            for (int i = 0; i < expression.Length; i++)
            {
                char c = expression[i];

                if (char.IsDigit(c))
                {
                    currentNumber.Append(c);
                }
                else if (c == ' ')
                {
                    if (currentNumber.Length > 0)
                    {
                        tokens.Add(currentNumber.ToString());
                        currentNumber.Clear();
                    }
                }
                else if (c == '+' || c == '-' || c == '*' || c == '/' || c == '(' || c == ')')
                {
                    if (currentNumber.Length > 0)
                    {
                        tokens.Add(currentNumber.ToString());
                        currentNumber.Clear();
                    }
                    tokens.Add(c.ToString());
                }
                else
                {
                    throw new ArgumentException($"Недопустимый символ: '{c}'");
                }
            }

            if (currentNumber.Length > 0)
            {
                tokens.Add(currentNumber.ToString());
            }

            return tokens;
        }

        /// Проверка корректности структуры выражения
        private static void ValidateExpression(List<string> tokens)
        {
            if (tokens.Count == 0)
            {
                throw new ArgumentException("Выражение не должно быть пустым");
            }

            int balance = 0;
            string previousToken = null;

            for (int i = 0; i < tokens.Count; i++)
            {
                string current = tokens[i];

                if (IsNumber(current))
                {
                    if (previousToken != null && IsNumber(previousToken))
                    {
                        throw new ArgumentException("Между числами должен быть оператор");
                    }
                }
                else if (IsOperator(current))
                {
                    if (i == 0)
                    {
                        throw new ArgumentException("Выражение не может начинаться с оператора");
                    }
                    if (i == tokens.Count - 1)
                    {
                        throw new ArgumentException("Выражение не может заканчиваться оператором");
                    }
                    if (previousToken != null && IsOperator(previousToken))
                    {
                        throw new ArgumentException($"Оператор не может стоять после оператора (обнаружено: {previousToken} {current})");
                    }
                    if (previousToken == "(")
                    {
                        throw new ArgumentException($"Оператор не может стоять после открывающей скобки (обнаружено: ( {current})");
                    }
                }
                else if (current == "(")
                {
                    balance++;
                    if (previousToken != null && IsNumber(previousToken))
                    {
                        throw new ArgumentException("Перед открывающей скобкой должен быть оператор");
                    }
                }
                else if (current == ")")
                {
                    balance--;
                    if (balance < 0)
                    {
                        throw new ArgumentException("Нарушен баланс скобок (закрывающих скобок больше)");
                    }
                    if (previousToken == "(")
                    {
                        throw new ArgumentException("Скобки не должны быть пустыми");
                    }
                    if (previousToken != null && IsOperator(previousToken))
                    {
                        throw new ArgumentException("Перед закрывающей скобкой не может быть оператора");
                    }
                }

                previousToken = current;
            }

            if (balance != 0)
            {
                throw new ArgumentException($"Нарушен баланс скобок (не закрыто {balance} скобок)");
            }
        }
     
        /// Преобразование выражения из инфиксной нотации в ПОЛИЗ
        public static string Convert(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
            {
                throw new ArgumentException("Выражение не должно быть пустым");
            }

            expression = expression.Trim();

            List<string> tokens = Tokenize(expression);

            ValidateExpression(tokens);

            Stack<string> operatorStack = new Stack<string>();
            List<string> output = new List<string>();

            foreach (string token in tokens)
            {
                if (IsNumber(token))
                {
                    output.Add(token);
                }
                else if (IsOperator(token))
                {
                    while (operatorStack.Count > 0 &&
                           IsOperator(operatorStack.Peek()) &&
                           GetPriority(operatorStack.Peek()) >= GetPriority(token))
                    {
                        output.Add(operatorStack.Pop());
                    }
                    operatorStack.Push(token);
                }
                else if (token == "(")
                {
                    operatorStack.Push(token);
                }
                else if (token == ")")
                {
                    while (operatorStack.Count > 0 && operatorStack.Peek() != "(")
                    {
                        output.Add(operatorStack.Pop());
                    }
                    if (operatorStack.Count > 0 && operatorStack.Peek() == "(")
                    {
                        operatorStack.Pop();
                    }
                    else
                    {
                        throw new ArgumentException("Нарушен баланс скобок");
                    }
                }
            }

            while (operatorStack.Count > 0)
            {
                string op = operatorStack.Pop();
                if (op == "(" || op == ")")
                {
                    throw new ArgumentException("Нарушен баланс скобок");
                }
                output.Add(op);
            }

            return string.Join(" ", output);
        }
    }
}