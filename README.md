# Sistema de Gestão de Clientes

Sistema desenvolvido em C# para gerenciar cadastro de clientes com categorização entre clientes comuns e VIP.

## Sobre o Projeto

Este sistema permite o controle completo de uma base de clientes, facilitando o cadastro, consulta e remoção de informações. Os dados são salvos automaticamente em formato JSON, garantindo persistência entre as execuções do programa.

## Funcionalidades

- Cadastro de clientes com categorização (Comum ou VIP)
- Listagem completa de clientes cadastrados
- Remoção de clientes do sistema
- Armazenamento automático de dados em JSON
- Interface interativa via console

## Tecnologias Utilizadas

- **C#** - Linguagem de programação
- **.NET 10.0** - Framework
- **System.Text.Json** - Serialização de dados

## Como Executar

### Pré-requisitos

- .NET SDK 10.0 ou superior instalado

### Executando o projeto

```bash
# Clone o repositório
git clone https://github.com/matheusmartins-net/GestorClientes.git

# Entre na pasta do projeto
cd GestorClientes

# Execute o programa
dotnet run
```

## Como Usar

Ao iniciar o programa, você verá um menu com as seguintes opções:

**1. Adicionar** - Cadastra um novo cliente

- Escolha entre Cliente Comum ou Cliente VIP
- Informe nome, email, telefone e documento (CPF/CNPJ)

**2. Consultar** - Lista todos os clientes cadastrados com suas informações

**3. Remover** - Remove um cliente específico através do seu ID

**4. Sair** - Encerra o programa

## Estrutura do Projeto

```
GestorClientes/
├── Cliente.cs              # Modelo de dados do cliente
├── Program.cs              # Lógica principal e menu
├── GestorClientes.csproj   # Configurações do projeto
└── clientes.json           # Dados persistidos (gerado automaticamente)
```

## Conceitos Aplicados

- Programação Orientada a Objetos
- Manipulação de listas e coleções
- Persistência de dados com JSON
- Validação de entradas do usuário
- Estruturas de controle e decisão
- Enumeradores (Enum)

## Autor

Desenvolvido por **Matheus** como projeto de aprendizado em C#

## Licença

Este projeto é de código aberto e está disponível para estudos e melhorias.
