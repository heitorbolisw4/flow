using System;
using api.Domain.Exceptions;
using System.Text.RegularExpressions;
/// <summary>
/// Logica para normalizar telefone
/// </summary>
public partial class NormalizadorTelefone
{

        public static string Normalizar(string telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                throw new DomainException("O Telefone é Obrigatorio");

            var digits = NonDigits().Replace(telefone, "");
            if (!digits.All(char.IsAsciiDigit))
                throw new DomainException("O telefone deve conter apenas digitos");


            if (digits.Length is 12 or 13 && digits.StartsWith("55"))
                digits = digits[2..];


            if (digits.Length is not (10 or 11))
                throw new DomainException("O telefone deve ter DDD + numero ( 10 ou 11 dígitos)");


            return digits;
        }
        [GeneratedRegex(@"[\s().+-]")]
        private static partial Regex NonDigits();

}
