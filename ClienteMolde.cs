using System;

namespace GestorClientes
{
    public class Cliente
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string TipoCliente { get; set; } // "Comum" ou "VIP"
        public string Documento { get; set; } // CPF ou CNPJ

        public Cliente(string nome, string email, string telefone, string tipoCliente, string documento)
        {
            Nome = nome;
            Email = email;
            Telefone = telefone;
            TipoCliente = tipoCliente;
            Documento = documento;
        }
    }
}