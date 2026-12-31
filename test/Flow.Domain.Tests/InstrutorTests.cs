using api.Domain;
using api.Domain.Enum;
using api.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Flow.Domain.Tests
{
    public class InstrutorTests
    {



        [Theory]
        [InlineData("abc")]
        [InlineData("3499")]
        [InlineData("349a99999999")]
        [InlineData("34a99999999")]
        [InlineData("  ")]
        [InlineData(null)]
        public void Criar_TelefoneInvalido_LancaException(string? telefone)
        {
            Assert.Throws<DomainException>(() => Instrutor.Criar(3, telefone!, Especialidade.Reabilitativa));
        }


        [Theory]
        [InlineData("(34) 9999-9999", "3499999999")]
        [InlineData("(34) 99999-0000", "34999990000")]
        [InlineData("34999990000", "34999990000")]
        [InlineData("+55 (34) 99999-0000", "34999990000")]
        [InlineData("55999990000", "55999990000")]
        public void Criar_TelefoneValido_GravaSoDigits(string? telefone, string esperado)
        {
            var insturtor = Instrutor.Criar(3, telefone!, Especialidade.Reabilitativa);
            Assert.Equal(esperado, insturtor.Telefone);
        }
    }
}
