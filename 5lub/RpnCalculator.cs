using System;
using System.Collections.Generic;

namespace PolizLab
{
    public static class RpnCalculator
    {
        /// Проверка, является ли токен оператором
        private static bool IsOperator(string token)
        {
            return token == "+" || token == "-" || token == "*" || token == "/";
        }

        /// Выполнение арифметической операции над двумя операндами
        private static int PerformOperation(int operand1, int operand2, string operation)
        {
            switch (operation)
            {
                case "+":
                    return operand1 + operand2;
                case "-":
                    return operand1 - operand2;
                case "*":
                    return operand1 * operand2;
                case "/":
                    if (operand2 == 0)
                    {
                        throw new DivideByZeroException("Деление на ноль невозможно");
                    }
                    return operand1 / operand2;
                default:
                    throw new ArgumentException($"Неизвестный оператор: {operation}");
            }
        }
   
        /// Вычисление выражения в ПОЛИЗ
        public static int Calculate(string rpnExpression)
        {
            if (string.IsNullOrWhiteSpace(rpnExpression))
            {
                throw new ArgumentException("Выражение не должно быть пустым");
            }

            string[] tokens = rpnExpression.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length == 0)
            {
                throw new ArgumentException("Выражение не содержит допустимых токенов");
            }

            Stack<int> stack = new Stack<int>();

            foreach (string token in tokens)
            {             
                if (int.TryParse(token, out int number))
                {
                    stack.Push(number);
                }
                else if (IsOperator(token))
                {
                    // Для бинарного оператора нужно как минимум 2 операнда
                    if (stack.Count < 2)
                    {
                        throw new InvalidOperationException(
                            $"Недостаточно операндов для выполнения операции '{token}'. " +
                            $"Требуется 2 операнда, доступно {stack.Count}");
                    }

                    int operand2 = stack.Pop();
                    int operand1 = stack.Pop();
                    int result = PerformOperation(operand1, operand2, token);
                    stack.Push(result);
                }
                else
                {
                    throw new ArgumentException($"Недопустимый токен в выражении: '{token}'");
                }
            }

            // После обработки всех токенов в стеке должен быть ровно один результат
            if (stack.Count == 0)
            {
                throw new InvalidOperationException("Выражение не содержит операндов");
            }

            if (stack.Count > 1)
            {
                throw new InvalidOperationException(
                    $"В выражении остались лишние операнды. " +
                    $"Результатов в стеке: {stack.Count}");
            }

            return stack.Pop();
        }
    }
}