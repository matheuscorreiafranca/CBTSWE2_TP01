# CBTSWE2 - Trabalho Pratico 01

Dupla: Matheus Correia de Franca e Davi Leite Coelho

Projeto `Command` desenvolvido conforme o PDF `CBTSWE2_TP_01.pdf`, seguindo a estrutura simples apresentada no repositorio de referencia: classes `Author`, `Book`, teste demonstrativo no prompt, repositorio CSV e hospedagem web no proprio projeto.

## Estrutura

- `Command/Domain/Author.cs`: entidade `Author`.
- `Command/Domain/Book.cs`: entidade `Book` com os construtores e metodos pedidos.
- `Command/TesteBook.cs`: classe de teste demonstrativa com livro de mais de um autor.
- `Command/Data/livros.csv`: repositorio de dados em arquivo CSV.
- `Command/Data/BookRepository.cs`: leitura do livro a partir do CSV.
- `Command/Program.cs`: executa o teste no prompt e hospeda a aplicacao web.

## Rotas solicitadas

| Rota | Retorno |
|---|---|
| `/livro/nome` | Nome do livro |
| `/livro/tostring` | Resultado de `ToString()` |
| `/livro/autores` | Resultado de `GetAuthorNames()` |
| `/livro/ApresentarLivro` | Pagina HTML com o nome do livro e a lista de autores |

## Executar

```powershell
dotnet run --project Command
```

Ao iniciar, o prompt apresenta a demonstracao dos metodos da classe `Book` e depois informa as rotas disponiveis.

## Testar

```powershell
dotnet test
```

## Gerar executavel

```powershell
dotnet publish Command -c Release -r win-x64 --self-contained false -o publish
.\publish\Command.exe
```
