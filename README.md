# Receitas do Bruno

Projeto **Code Developer**: site de gestão de receitas e utilizadores.

- **Backend:** .NET 10, Web API REST, Entity Framework Core, SQL Server LocalDB, autenticação JWT.
- **Frontend:** Angular (aplicação de página única), Bootstrap, com um tema próprio: cores quentes, letras Pacifico (títulos) e Baloo 2 (texto), logótipo e ícone de chapéu de cozinheiro.
- **Testes:** 71 testes unitários no backend (xUnit) e 39 no Angular (Vitest).

## Antes de começar

Este projeto foi feito para **Windows**: a base de dados usa o **SQL Server LocalDB**, que só existe nesse sistema. Os requisitos completos estão em **Como correr**.

**Num Mac:** o backend não corre diretamente, porque o LocalDB não existe no macOS. Deve usar-se uma máquina virtual com Windows e instalar lá os requisitos. O site (Angular) corre em qualquer sistema, mas precisa da API a funcionar.

## Funcionalidades

**Qualquer visitante**
- Ver e pesquisar receitas (texto, ingrediente, categoria, dificuldade e duração máxima).
- Ver o detalhe de uma receita, com a classificação em estrelas e os comentários.
- Registar-se.

**Utilizador registado**
- Propor receitas (ficam por validar até o administrador as aprovar), editar e apagar as suas, e ver a página **As minhas receitas**.
- Comentar receitas, classificar de 1 a 5 estrelas e marcar favoritas (coração).
- Propor ingredientes novos.
- **Área pessoal**: ver e alterar o nome, o email e a palavra-passe.

**Administrador**
- Validar receitas e editar qualquer receita.
- Gerir utilizadores (bloquear e desbloquear).
- Introduzir ingredientes e validar, editar ou recusar as propostas dos utilizadores.

## Regras de negócio principais

- Uma receita nova nasce **por validar**. O público só vê as validadas; o autor e o administrador veem também as por validar.
- Só o **autor** ou o **administrador** podem editar ou apagar uma receita.
- Cada ingrediente tem um **tipo de medida**, que define as unidades permitidas:
  - **Unidade** (ovos, alho, cebola...): só "unidade", e a quantidade tem de ser um número inteiro.
  - **Peso** (farinha, sal, batata...): `g` ou `kg`, com decimais.
  - **Volume** (leite, azeite...): `ml` ou `l`, com decimais.
- Os ingredientes propostos por utilizadores ficam **por validar** e só aparecem nas receitas depois de o administrador os validar. Os já validados não se podem alterar.
- **Classificação:** um voto por utilizador e receita (o utilizador pode alterar o voto). O autor não vota na própria receita, e só se votam receitas validadas. A média mostra-se **arredondada para inteiro** (3,5 ou menos desce para 3; acima disso sobe para 4).
- Um utilizador **bloqueado** não consegue entrar. Os administradores não se podem bloquear.
- As palavras-passe guardam-se **cifradas** (nunca em texto).

## Estrutura do repositório

| Pasta | Conteúdo |
|---|---|
| `Receitas.Models` | Entidades, DTOs e regras (unidades, média da classificação) |
| `Receitas.DAL` | Acesso a dados: DbContext, migrações, repositórios e seed |
| `Receitas.Services` | Regras de negócio e autenticação |
| `Receitas.API` | Web API REST (controladores) |
| `Receitas.Tests` | Testes unitários do backend |
| `receitas-web` | Aplicação Angular (front office e back office em `/admin`) |
| `POSTMAN` | Coleção do Postman com todos os pedidos |

## Como correr

### Requisitos

- Visual Studio com a carga de trabalho **ASP.NET e desenvolvimento Web** (inclui o SQL Server LocalDB) e o **SDK do .NET 10**.
- **Node.js** (versão LTS recente) e o **Angular CLI** (`npm install -g @angular/cli`).
- **Git**, para descarregar o projeto: `git clone https://github.com/d4rknesspt/Receitas.git`

### 1. Backend

1. Abrir `Receitas.slnx` no Visual Studio.
2. Definir `Receitas.API` como projeto de arranque, com o perfil **https**, e carregar em **F5**.
3. Na primeira execução, a API **cria sozinha a base de dados** `ReceitasDb` (em `(localdb)\MSSQLLocalDB`), aplica as migrações e insere os dados de exemplo (21 receitas, 28 ingredientes e 3 utilizadores). Não é preciso fazer mais nada.

A API fica em `https://localhost:7031`. Se o browser não confiar no certificado de desenvolvimento, correr uma vez: `dotnet dev-certs https --trust`.

Para repor os dados de exemplo (opcional): parar a API e, na pasta do repositório, correr:

```
dotnet tool install --global dotnet-ef
dotnet restore
dotnet ef database drop --project Receitas.DAL --startup-project Receitas.API --force
```

(A primeira linha só é precisa se a ferramenta `dotnet-ef` ainda não estiver instalada.) Ao arrancar de novo, a API volta a criar a base e os dados.

### 2. Frontend

Num terminal, com a API a correr:

```
cd receitas-web
npm install
ng serve
```

Abrir `http://localhost:4200`. (A API só aceita pedidos vindos desse endereço.)

As letras do site (Pacifico e Baloo 2) são instaladas pelo `npm install`, por isso o site tem o mesmo aspeto sem ligação à internet.

## Utilizadores de teste

| Perfil | Email | Palavra-passe |
|---|---|---|
| Administrador | `admin@receitas.pt` | `Admin123!` |
| Utilizador (Filipe) | `filipe@receitas.pt` | `Formador123!` |
| Utilizador de teste | `utilizador@receitas.pt` | `Teste123!` |

São contas fictícias, criadas só para avaliação.

## Testes unitários

- **Backend** (regras de negócio, serviços e repositórios, com SQLite em memória): `dotnet test Receitas.Tests`
- **Frontend** (componentes e serviços): na pasta `receitas-web`, `ng test --watch=false`

## Coleção do Postman

Importar o ficheiro da pasta `POSTMAN`. A variável `baseUrl` está em `https://localhost:7031`. O pedido **Login** guarda o token automaticamente, e os pedidos seguintes usam-no.

Ordem sugerida: **Login**, **Criar receita**, Atualizar, Validar e Apagar receita; **Login Filipe**, **Propor ingrediente**, **Login** (administrador), Editar e Validar ingrediente; **Listar utilizadores**, Bloquear e Desbloquear. Quando um pedido responde **401**, o token expirou (dura 60 minutos): basta voltar a fazer o login. Para os comentários: Criar comentário e depois Apagar comentário. Para as outras funcionalidades, com o Login Filipe: Listar favoritos, Desmarcar e Marcar favorita; Ver perfil, Atualizar perfil e Alterar palavra-passe.

## Notas

- Projeto para curso: a chave do token JWT e as palavras-passe de teste estão no código para facilitar a avaliação. Num sistema real ficariam fora do repositório (variáveis de ambiente ou um cofre de segredos).
- O trabalho foi desenvolvido em branches por funcionalidade, juntos ao `main` por Pull Request.