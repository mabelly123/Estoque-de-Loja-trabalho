# Loja Estoque — Trabalho Prático C# / .NET Core

## Identificação

- **Integrantes:** Igor Antonini Correa Leles e Mabelly Alves Leonel
- **Domínio:** Estoque de Loja — `Categoria (1) → Produto (N)`

## Estrutura da solução

```
LojaEstoque.sln
├── LojaEstoque.Domain          → entidades, interfaces de repositório, exceções de negócio
├── LojaEstoque.Infrastructure  → AppDbContext, mapeamentos EF Core, Migrations (PostgreSQL), repositórios
├── LojaEstoque.Application     → serviços com as regras de negócio
└── LojaEstoque.Web             → MVC (Razor) + API REST (api/categorias, api/produtos) + Swagger
```

### Entidades

| Categoria | Produto |
|---|---|
| Id | Id |
| Nome | Nome |
| Descricao | Preco (decimal) |
| DataCriacao (date) | Quantidade (int) |
| | DataCadastro (date) |
| | CategoriaId (FK) |

### Regras de negócio (camada Application)

1. Não permite excluir uma **Categoria** que possui produtos vinculados.
2. **Produto** com preço menor ou igual a zero ou quantidade negativa não é aceito.
3. **Produto** não pode ser cadastrado com data retroativa.
4. Não permite duas categorias com o mesmo nome.

Violações lançam `BusinessException` (retorna **400** na API e mensagem de erro nas telas).

## Pré-requisitos

- .NET SDK 8
- PostgreSQL rodando em `localhost:5432` com usuário `postgres` / senha `postgres`

String de conexão (`LojaEstoque.Web/appsettings.json`):

```
Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres
```

## Comandos de execução

Na raiz do repositório:

```bash
# 1. restaurar pacotes e a ferramenta dotnet-ef
dotnet restore
dotnet tool restore

# 2. aplicar as migrations (cria o banco trabalho_dotnet e as tabelas)
dotnet ef database update --project LojaEstoque.Infrastructure --startup-project LojaEstoque.Web

# 3. rodar a aplicação
dotnet run --project LojaEstoque.Web
```

> Se preferir a ferramenta global: `dotnet tool install --global dotnet-ef --version 8.0.11`

Acesse:

- Interface web: http://localhost:5231
- Swagger: http://localhost:5231/swagger

## API REST

| Método | Rota | Retorno |
|---|---|---|
| GET | `/api/produtos` | 200 |
| GET | `/api/produtos/{id}` | 200 / 404 |
| POST | `/api/produtos` | 201 / 400 |
| PUT | `/api/produtos/{id}` | 200 / 400 / 404 |
| DELETE | `/api/produtos/{id}` | 204 / 404 |

Os mesmos endpoints existem para `/api/categorias`.

### Exemplo POST — `/api/produtos`

> Antes, crie uma categoria (pela tela ou via `POST /api/categorias` com `{ "nome": "Eletrônicos", "descricao": "Aparelhos" }`).

```json
{
  "nome": "Mouse sem fio",
  "preco": 89.90,
  "quantidade": 15,
  "categoriaId": 1
}
```

`dataCadastro` é opcional (padrão: data atual).

### Exemplo PUT — `/api/produtos/1`

```json
{
  "nome": "Mouse sem fio Logitech",
  "preco": 99.90,
  "quantidade": 20,
  "categoriaId": 1
}
```

Também há o arquivo `LojaEstoque.Web/LojaEstoque.Web.http` com todas as requisições prontas.
