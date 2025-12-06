using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace GestorClientes
{
    class Program
    {
        static List<Cliente> listaClientes = new List<Cliente>();
        enum Menu { Adicionar = 1, Consultar, Remover, Sair }

        static void Main(string[] args)
        {
            CarregarDados();

            Console.WriteLine("\n\t\t----| Bem Vindo ao Sistema de Gestão de Clientes |----\n");
            bool condSair = false;

            while (!condSair)
            {
                Console.WriteLine("\n1 - Adicionar\n2 - Consultar\n3 - Remover\n4 - Sair");
                Console.Write("\nDigite a opção: ");

                if (!int.TryParse(Console.ReadLine(), out int opcao))
                {
                    Console.WriteLine("Opção inválida!");
                    continue;
                }

                Menu enumOpcao = (Menu)opcao;

                switch (enumOpcao)
                {
                    case Menu.Adicionar:
                        Adicionar();
                        break;
                    case Menu.Consultar:
                        Consultar();
                        break;
                    case Menu.Remover:
                        Remover();
                        break;
                    case Menu.Sair:
                        condSair = true;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

        static void Adicionar()
        {
            Console.WriteLine("\n=== Tipo de Cliente ===");
            Console.WriteLine("1 - Cliente Comum");
            Console.WriteLine("2 - Cliente VIP");
            Console.Write("Escolha: ");

            if (!int.TryParse(Console.ReadLine(), out int tipo) || (tipo != 1 && tipo != 2))
            {
                Console.WriteLine("Opção inválida!");
                return;
            }

            string tipoCliente = tipo == 1 ? "Comum" : "VIP";

            Console.Write("\nNome do Cliente: ");
            string nome = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Telefone: ");
            string telefone = Console.ReadLine() ?? "";

            Console.Write("CPF/CNPJ: ");
            string documento = Console.ReadLine() ?? "";

            var cliente = new Cliente(nome, email, telefone, tipoCliente, documento);
            listaClientes.Add(cliente);

            if (SalvarDados())
                Console.WriteLine("Cliente adicionado!");
            else
                Console.WriteLine("Cliente adicionado, mas houve erro ao salvar dados.");
        }

        static void Consultar()
        {
            Console.WriteLine("\n=== Lista de Clientes ===");

            if (listaClientes.Count == 0)
            {
                Console.WriteLine("Nenhum cliente cadastrado");
                return;
            }

            for (int i = 0; i < listaClientes.Count; i++)
            {
                var c = listaClientes[i];
                Console.WriteLine($"\n{i} - {c.Nome} [{c.TipoCliente}]");
                Console.WriteLine($"    Email: {c.Email}");
                Console.WriteLine($"    Telefone: {c.Telefone}");
                Console.WriteLine($"    Documento: {c.Documento}");
            }
        }

        static void Remover()
        {
            if (listaClientes.Count == 0)
            {
                Console.WriteLine("\nNenhum cliente cadastrado.");
                return;
            }

            Consultar();
            Console.Write("\nDigite o ID do cliente para remover: ");
            if (int.TryParse(Console.ReadLine(), out int indice) && indice >= 0 && indice < listaClientes.Count)
            {
                listaClientes.RemoveAt(indice);
                if (SalvarDados())
                    Console.WriteLine("Cliente removido com sucesso!");
                else
                    Console.WriteLine("Cliente removido, mas houve erro ao salvar dados.");
            }
            else
            {
                Console.WriteLine("Índice inválido!");
            }
        }

        static bool SalvarDados()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(listaClientes, options);
                File.WriteAllText("clientes.json", json);
                return true;
            }
            catch
            {
                return false;
            }
        }

        static void CarregarDados()
        {
            if (File.Exists("clientes.json"))
            {
                try
                {
                    string json = File.ReadAllText("clientes.json");
                    listaClientes = JsonSerializer.Deserialize<List<Cliente>>(json) ?? new List<Cliente>();
                }
                catch
                {
                    listaClientes = new List<Cliente>();
                }
            }
        }
    }
}