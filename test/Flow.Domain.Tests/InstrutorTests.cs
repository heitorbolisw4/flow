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
        private const string TelefoneValido = "34999990000";

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Criar_NomeVazio_LancaException(string? nome)
        {
            Assert.Throws<DomainException>(() => Instrutor.Criar(3, nome!, TelefoneValido, Especialidade.Reabilitativa));
        }

        [Fact]
        public void Criar_NomeAcimaDoMaximo_LancaException()
        {
            var nome = new string('a', Instrutor.NomeMaxLength + 1);
            Assert.Throws<DomainException>(() => Instrutor.Criar(3, nome, TelefoneValido, Especialidade.Reabilitativa));
        }

        [Fact]
        public void Criar_NomeNoMaximo_Aceita()
        {
            var nome = new string('a', Instrutor.NomeMaxLength);
            var instrutor = Instrutor.Criar(3, nome, TelefoneValido, Especialidade.Reabilitativa);
            Assert.Equal(nome, instrutor.Nome);
        }

        [Fact]
        public void Criar_NomeComEspacosNasPontas_GravaSemEspacos()
        {
            var instrutor = Instrutor.Criar(3, "  Maria Silva  ", TelefoneValido, Especialidade.Reabilitativa);
            Assert.Equal("Maria Silva", instrutor.Nome);
        }

        [Fact]
        public void Criar_NomeComEspacosAlemDoMaximo_AceitaSeOTextoCabe()
        {
            var nome = "  " + new string('a', Instrutor.NomeMaxLength) + "  ";
            var instrutor = Instrutor.Criar(3, nome, TelefoneValido, Especialidade.Reabilitativa);
            Assert.Equal(Instrutor.NomeMaxLength, instrutor.Nome.Length);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("   ")]
        public void AlterarNome_NomeVazio_LancaExceptionEMantemNome(string? nome)
        {
            var instrutor = Instrutor.Criar(3, "Maria", TelefoneValido, Especialidade.Reabilitativa);
            Assert.Throws<DomainException>(() => instrutor.AlterarNome(nome!));
            Assert.Equal("Maria", instrutor.Nome);
        }

        [Fact]
        public void AlterarNome_NomeValido_GravaNormalizado()
        {
            var instrutor = Instrutor.Criar(3, "Maria", TelefoneValido, Especialidade.Reabilitativa);
            instrutor.AlterarNome("  Ana Souza ");
            Assert.Equal("Ana Souza", instrutor.Nome);
        }




        [Theory]
        [InlineData("abc")]
        [InlineData("3499")]
        [InlineData("349a99999999")]
        [InlineData("34a99999999")]
        [InlineData("  ")]
        [InlineData(null)]
        public void Criar_TelefoneInvalido_LancaException(string? telefone)
        {
            Assert.Throws<DomainException>(() => Instrutor.Criar(3, "Maria", telefone!, Especialidade.Reabilitativa));
        }


        [Theory]
        [InlineData("(34) 9999-9999", "3499999999")]
        [InlineData("(34) 99999-0000", "34999990000")]
        [InlineData("34999990000", "34999990000")]
        [InlineData("+55 (34) 99999-0000", "34999990000")]
        [InlineData("55999990000", "55999990000")]
        public void Criar_TelefoneValido_GravaSoDigits(string? telefone, string esperado)
        {
            var insturtor = Instrutor.Criar(3, "Maria", telefone!, Especialidade.Reabilitativa);
            Assert.Equal(esperado, insturtor.Telefone);
        }
    }
}
