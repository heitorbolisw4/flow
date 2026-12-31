using System;
using api.Domain.Exceptions;
using api.Domain;

namespace Flow.Domain.Tests
{

    public class AlunoTests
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
            Assert.Throws<DomainException>(() => Aluno.Criar(3, telefone!, null, new DateOnly(1990, 5, 15)));
	    }

        [Theory]
        [InlineData("(34) 9999-9999", "3499999999")]
        [InlineData("(34) 99999-0000", "34999990000")]
        [InlineData("34999990000", "34999990000")]
        [InlineData("+55 (34) 99999-0000", "34999990000")]
        [InlineData("55999990000", "55999990000")]
        public void Criar_TelefoneValido_GravaSoDigits(string? telefone, string esperado)
        {
            var insturtor = Aluno.Criar(3, telefone!, null,new DateOnly(1990, 5, 15));
            Assert.Equal(esperado, insturtor.Telefone);
        }
    }

}
