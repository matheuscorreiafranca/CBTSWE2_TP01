# CBTSWE2 — Trabalho Prático 01

Aplicação Command em ASP.NET Core que modela livros com múltiplos autores, persiste o acervo em SQLite e hospeda uma interface web responsiva.

## Executar

Requer o .NET SDK 9.

```powershell
dotnet restore
dotnet run --project Command
```

Abra o endereço informado no prompt (normalmente `http://localhost:5000`). O banco é criado automaticamente em `Command/data/library.db` e recebe dois livros iniciais.

## Rotas solicitadas

| Rota | Resposta |
|---|---|
| `/livro/nome` | Nome do livro |
| `/livro/tostring` | Resultado de `ToString()` |
| `/livro/autores` | Resultado de `GetAuthorNames()` |
| `/livro/ApresentarLivro` | Página HTML com o livro e seus autores |

A interface usa ainda a API `/api/books` para listar, cadastrar e excluir títulos.

## Testes e produto final

```powershell
dotnet test
dotnet publish Command -c Release -r win-x64 --self-contained false -o publish
./publish/Command.exe
```

`BookTests` instancia um livro com mais de um autor e demonstra todos os métodos pedidos no diagrama. `BookRepositoryTests` verifica a persistência do agregado.

## Estrutura

- `Command/Domain`: entidades `Book` e `Author`.
- `Command/Data`: Entity Framework Core, SQLite e repositório.
- `Command/Contracts`: contrato validável de cadastro.
- `Command/wwwroot`: interface, estilos e comportamento do catálogo.
- `Command.Tests`: testes de domínio e persistência.
