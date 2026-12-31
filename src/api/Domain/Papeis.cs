namespace api.Domain;

// Papéis (roles) do Identity. Ver RN-06 em doc/Regras.md.
public static class Papeis
{
    public const string Admin = "Admin";
    public const string Instrutor = "Instrutor";
    public const string Aluno = "Aluno";

    public static readonly string[] Todos = [Admin, Instrutor, Aluno];
}
