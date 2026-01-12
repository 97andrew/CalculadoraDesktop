using System;

public class Calculadora
{
    /// <summary>
    /// Executa uma operação matemática básica.
    /// </summary>
    /// <param name="a">Primeiro número</param>
    /// <param name="b">Segundo número</param>
    /// <param name="operacao">Operação (+ - * /)</param>
    /// <returns>Resultado do cálculo</returns>
    public static double Calcular(double a, double b, string operacao)
    {
        // Switch expression moderna (C# atual)
        return operacao switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,

            // Validação importante: divisão por zero
            "/" => b == 0
                    ? throw new Exception("Não é possível dividir por zero")
                    : a / b,

            // Operação inválida
            _ => throw new Exception("Operação inválida")
        };
    }
}