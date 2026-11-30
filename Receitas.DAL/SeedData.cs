using Microsoft.AspNetCore.Identity;
using Receitas.Models;

namespace Receitas.DAL;

public static class SeedData
{
    public static void Inicializar(ReceitasDbContext db)
    {
        if (db.Categorias.Any())
        {
            return;
        }

        var hasher = new PasswordHasher<Utilizador>();

        var admin = new Utilizador
        {
            Nome = "Administrador",
            Email = "admin@receitas.pt",
            Perfil = Perfil.Administrador
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

        var filipe = new Utilizador
        {
            Nome = "Filipe",
            Email = "filipe@receitas.pt",
            Perfil = Perfil.Utilizador
        };
        filipe.PasswordHash = hasher.HashPassword(filipe, "Formador123!");

        var teste = new Utilizador
        {
            Nome = "Utilizador Teste",
            Email = "utilizador@receitas.pt",
            Perfil = Perfil.Utilizador
        };
        teste.PasswordHash = hasher.HashPassword(teste, "Teste123!");

        db.Utilizadores.AddRange(admin, filipe, teste);

        var sobremesa = new Categoria { Nome = "Sobremesa" };
        var sopa = new Categoria { Nome = "Sopa" };
        var pratoPrincipal = new Categoria { Nome = "Prato principal" };
        var entrada = new Categoria { Nome = "Entrada" };
        var peixe = new Categoria { Nome = "Peixe e marisco" };

        db.Categorias.AddRange(sobremesa, sopa, pratoPrincipal, entrada, peixe);

        Ingrediente Novo(string nome, TipoMedida tipo) =>
            new() { Nome = nome, Validado = true, TipoMedida = tipo };

        var farinha = Novo("Farinha", TipoMedida.Peso);
        var ovos = Novo("Ovos", TipoMedida.Unidade);
        var leite = Novo("Leite", TipoMedida.Volume);
        var acucar = Novo("Açúcar", TipoMedida.Peso);
        var batata = Novo("Batata", TipoMedida.Peso);
        var cebola = Novo("Cebola", TipoMedida.Unidade);
        var frango = Novo("Frango", TipoMedida.Peso);
        var arroz = Novo("Arroz", TipoMedida.Peso);
        var alho = Novo("Alho", TipoMedida.Unidade);
        var limao = Novo("Limão", TipoMedida.Unidade);
        var sal = Novo("Sal", TipoMedida.Peso);
        var manteiga = Novo("Manteiga", TipoMedida.Peso);
        var chocolate = Novo("Chocolate negro", TipoMedida.Peso);
        var fermento = Novo("Fermento em pó", TipoMedida.Peso);
        var cenoura = Novo("Cenoura", TipoMedida.Peso);
        var tomate = Novo("Tomate", TipoMedida.Peso);
        var bacalhau = Novo("Bacalhau", TipoMedida.Peso);
        var carnePicada = Novo("Carne picada", TipoMedida.Peso);
        var massa = Novo("Massa esparguete", TipoMedida.Peso);
        var chourico = Novo("Chouriço", TipoMedida.Peso);
        var couve = Novo("Couve galega", TipoMedida.Peso);
        var salmao = Novo("Salmão", TipoMedida.Peso);
        var camarao = Novo("Camarão", TipoMedida.Peso);
        var graoDeBico = Novo("Grão-de-bico", TipoMedida.Peso);
        var azeite = Novo("Azeite", TipoMedida.Volume);
        var agua = Novo("Água", TipoMedida.Volume);
        var natas = Novo("Natas", TipoMedida.Volume);
        var oleo = Novo("Óleo de girassol", TipoMedida.Volume);

        db.Ingredientes.AddRange(
            farinha, ovos, leite, acucar, batata, cebola, frango, arroz,
            alho, limao, sal, manteiga, chocolate, fermento, cenoura, tomate,
            bacalhau, carnePicada, massa, chourico, couve, salmao, camarao,
            graoDeBico, azeite, agua, natas, oleo);

        db.SaveChanges();

        ReceitaIngrediente L(Ingrediente ingrediente, decimal quantidade, string unidade) =>
            new() { Ingrediente = ingrediente, Quantidade = quantidade, Unidade = unidade };

        Receita R(
            string titulo,
            string preparacao,
            Categoria categoria,
            Dificuldade dificuldade,
            int minutos,
            Utilizador autor,
            bool validada,
            params ReceitaIngrediente[] ingredientes) =>
            new()
            {
                Titulo = titulo,
                ModoPreparacao = preparacao,
                Categoria = categoria,
                Dificuldade = dificuldade,
                DuracaoMinutos = minutos,
                Autor = autor,
                Validada = validada,
                Ingredientes = ingredientes.ToList()
            };

        var panquecas = R(
            "Panquecas",
            "Misture a farinha, os ovos, o leite e o açúcar até obter uma massa lisa. Leve a uma frigideira antiaderente e vire quando surgirem bolhas.",
            sobremesa, Dificuldade.Facil, 20, admin, true,
            L(farinha, 200, "g"), L(ovos, 2, "unidade"), L(leite, 300, "ml"), L(acucar, 15, "g"));

        var sopaLegumes = R(
            "Sopa de legumes",
            "Coza a batata e a cebola em água com sal. Triture tudo e sirva quente.",
            sopa, Dificuldade.Facil, 35, admin, true,
            L(batata, 500, "g"), L(cebola, 1, "unidade"));

        var arrozFrango = R(
            "Arroz de frango",
            "Refogue a cebola, junte o frango em pedaços e deixe cozinhar. Acrescente o arroz e água e cozinhe até ficar no ponto.",
            pratoPrincipal, Dificuldade.Media, 50, teste, true,
            L(frango, 500, "g"), L(arroz, 250, "g"), L(cebola, 1, "unidade"));

        var bacalhauBras = R(
            "Bacalhau à Brás",
            "Refogue a cebola e o alho no azeite. Junte as batatas fritas em palitos e o bacalhau desfiado. Misture os ovos batidos e mexa até ficarem cremosos. Tempere com sal.",
            peixe, Dificuldade.Media, 40, filipe, true,
            L(bacalhau, 400, "g"), L(batata, 300, "g"), L(ovos, 6, "unidade"), L(cebola, 2, "unidade"),
            L(alho, 2, "unidade"), L(azeite, 60, "ml"), L(sal, 4, "g"));

        var bacalhauNatas = R(
            "Bacalhau com natas",
            "Cozinhe o bacalhau e as batatas. Prepare um molho com manteiga, farinha, leite e natas. Monte em camadas e leve ao forno até gratinar.",
            peixe, Dificuldade.Media, 60, admin, true,
            L(bacalhau, 500, "g"), L(batata, 600, "g"), L(natas, 200, "ml"), L(leite, 200, "ml"),
            L(manteiga, 30, "g"), L(farinha, 30, "g"), L(cebola, 1, "unidade"));

        var arrozDoce = R(
            "Arroz doce",
            "Leve o leite a ferver com a casca de limão. Junte o arroz e cozinhe, mexendo. Adicione o açúcar e as gemas, e deixe engrossar.",
            sobremesa, Dificuldade.Media, 45, teste, true,
            L(arroz, 150, "g"), L(leite, 1, "l"), L(acucar, 120, "g"), L(ovos, 2, "unidade"),
            L(limao, 1, "unidade"), L(sal, 2, "g"));

        var mousse = R(
            "Mousse de chocolate",
            "Derreta o chocolate em banho-maria. Junte as gemas e o açúcar, envolva as natas batidas e as claras em castelo. Leve ao frio durante algumas horas.",
            sobremesa, Dificuldade.Media, 30, filipe, true,
            L(chocolate, 200, "g"), L(ovos, 4, "unidade"), L(acucar, 50, "g"), L(natas, 200, "ml"));

        var boloCenoura = R(
            "Bolo de cenoura",
            "Triture a cenoura com os ovos, o açúcar e o óleo. Misture a farinha e o fermento e leve ao forno a 180 graus durante cerca de 40 minutos.",
            sobremesa, Dificuldade.Facil, 60, admin, true,
            L(cenoura, 300, "g"), L(ovos, 3, "unidade"), L(acucar, 200, "g"), L(farinha, 250, "g"),
            L(oleo, 150, "ml"), L(fermento, 10, "g"));

        var paoDeLo = R(
            "Pão de ló",
            "Bata os ovos com o açúcar até triplicarem de volume. Envolva a farinha com cuidado e leve ao forno a 170 graus durante 25 minutos.",
            sobremesa, Dificuldade.Media, 40, teste, true,
            L(ovos, 6, "unidade"), L(acucar, 200, "g"), L(farinha, 150, "g"));

        var sopaTomate = R(
            "Sopa de tomate",
            "Refogue a cebola e o alho no azeite, junte o tomate e a água e deixe cozinhar. Triture e tempere com sal.",
            sopa, Dificuldade.Facil, 30, filipe, true,
            L(tomate, 800, "g"), L(cebola, 1, "unidade"), L(alho, 2, "unidade"), L(agua, 1, "l"),
            L(azeite, 40, "ml"), L(sal, 5, "g"));

        var caldoVerde = R(
            "Caldo verde",
            "Cozinhe a batata com a cebola e o alho. Triture, junte a couve cortada muito fina e o chouriço em rodelas, e deixe ferver mais uns minutos.",
            sopa, Dificuldade.Facil, 40, admin, true,
            L(batata, 600, "g"), L(couve, 300, "g"), L(chourico, 100, "g"), L(cebola, 1, "unidade"),
            L(alho, 2, "unidade"), L(azeite, 50, "ml"), L(agua, 1.5m, "l"));

        var bolonhesa = R(
            "Esparguete à bolonhesa",
            "Refogue a cebola e o alho, junte a carne picada e deixe alourar. Acrescente o tomate e cozinhe em lume brando. Sirva sobre o esparguete cozido.",
            pratoPrincipal, Dificuldade.Facil, 45, teste, true,
            L(massa, 400, "g"), L(carnePicada, 500, "g"), L(tomate, 500, "g"), L(cebola, 1, "unidade"),
            L(alho, 2, "unidade"), L(azeite, 40, "ml"), L(sal, 5, "g"));

        var frangoForno = R(
            "Frango no forno com batatas",
            "Tempere o frango com alho, limão, azeite e sal. Disponha as batatas à volta e leve ao forno a 200 graus durante cerca de uma hora.",
            pratoPrincipal, Dificuldade.Facil, 70, admin, true,
            L(frango, 1.2m, "kg"), L(batata, 800, "g"), L(alho, 3, "unidade"), L(limao, 1, "unidade"),
            L(azeite, 60, "ml"), L(sal, 8, "g"));

        var salmaoGrelhado = R(
            "Salmão grelhado",
            "Tempere o salmão com sal, alho e limão. Grelhe de ambos os lados e regue com um fio de azeite antes de servir.",
            peixe, Dificuldade.Facil, 25, filipe, true,
            L(salmao, 600, "g"), L(limao, 1, "unidade"), L(azeite, 30, "ml"), L(sal, 3, "g"),
            L(alho, 1, "unidade"));

        var arrozTomate = R(
            "Arroz de tomate",
            "Refogue a cebola e o alho no azeite, junte o tomate e deixe apurar. Acrescente o arroz e a água a ferver e cozinhe até ficar solto.",
            pratoPrincipal, Dificuldade.Facil, 35, teste, true,
            L(arroz, 300, "g"), L(tomate, 400, "g"), L(cebola, 1, "unidade"), L(alho, 2, "unidade"),
            L(azeite, 40, "ml"), L(agua, 600, "ml"), L(sal, 5, "g"));

        var tortilha = R(
            "Tortilha de batata",
            "Frite as batatas e a cebola em azeite. Misture com os ovos batidos e cozinhe a tortilha dos dois lados numa frigideira.",
            entrada, Dificuldade.Facil, 35, admin, true,
            L(ovos, 6, "unidade"), L(batata, 500, "g"), L(cebola, 1, "unidade"), L(azeite, 80, "ml"),
            L(sal, 4, "g"));

        var saladaGrao = R(
            "Salada de grão-de-bico",
            "Escorra o grão-de-bico e misture com o tomate e a cebola picados. Tempere com azeite, sumo de limão e sal.",
            entrada, Dificuldade.Facil, 15, filipe, true,
            L(graoDeBico, 400, "g"), L(tomate, 200, "g"), L(cebola, 1, "unidade"), L(azeite, 40, "ml"),
            L(limao, 1, "unidade"), L(sal, 3, "g"));

        var camaraoAlho = R(
            "Camarão ao alho",
            "Aloure o alho laminado no azeite e na manteiga. Junte o camarão e salteie até ficar rosado. Termine com sumo de limão.",
            peixe, Dificuldade.Facil, 20, teste, true,
            L(camarao, 500, "g"), L(alho, 4, "unidade"), L(azeite, 80, "ml"), L(limao, 1, "unidade"),
            L(manteiga, 20, "g"), L(sal, 3, "g"));

        var pudim = R(
            "Pudim flan",
            "Faça um caramelo com parte do açúcar e forre a forma. Bata os ovos com o resto do açúcar e o leite, deite na forma e cozinhe em banho-maria no forno.",
            sobremesa, Dificuldade.Media, 90, admin, true,
            L(ovos, 5, "unidade"), L(leite, 500, "ml"), L(acucar, 200, "g"));

        var panados = R(
            "Panados de frango",
            "Tempere o frango, passe por farinha e ovo batido e frite em óleo quente até dourar. Sirva com limão.",
            pratoPrincipal, Dificuldade.Facil, 30, filipe, true,
            L(frango, 600, "g"), L(ovos, 2, "unidade"), L(farinha, 100, "g"), L(oleo, 300, "ml"),
            L(sal, 4, "g"), L(limao, 1, "unidade"));

        var boloLeite = R(
            "Bolo de leite",
            "Bata os ovos com o açúcar, junte o leite e o óleo e, por fim, a farinha com o fermento. Leve ao forno a 180 graus durante 40 minutos.",
            sobremesa, Dificuldade.Facil, 50, filipe, false,
            L(ovos, 3, "unidade"), L(acucar, 200, "g"), L(farinha, 250, "g"), L(fermento, 10, "g"),
            L(leite, 125, "ml"), L(oleo, 100, "ml"));

        db.Receitas.AddRange(
            panquecas, sopaLegumes, arrozFrango, bacalhauBras, bacalhauNatas, arrozDoce, mousse,
            boloCenoura, paoDeLo, sopaTomate, caldoVerde, bolonhesa, frangoForno, salmaoGrelhado,
            arrozTomate, tortilha, saladaGrao, camaraoAlho, pudim, panados, boloLeite);

        db.SaveChanges();

        db.Classificacoes.AddRange(
            new Classificacao { Receita = panquecas, Utilizador = filipe, Valor = 5 },
            new Classificacao { Receita = panquecas, Utilizador = teste, Valor = 4 },
            new Classificacao { Receita = bacalhauBras, Utilizador = admin, Valor = 5 },
            new Classificacao { Receita = bacalhauBras, Utilizador = teste, Valor = 5 },
            new Classificacao { Receita = arrozDoce, Utilizador = filipe, Valor = 3 },
            new Classificacao { Receita = arrozDoce, Utilizador = admin, Valor = 4 },
            new Classificacao { Receita = mousse, Utilizador = admin, Valor = 4 },
            new Classificacao { Receita = caldoVerde, Utilizador = filipe, Valor = 5 });

        db.Comentarios.AddRange(
            new Comentario
            {
                Receita = panquecas,
                Utilizador = filipe,
                Texto = "Ficaram ótimas, a massa fica mesmo leve.",
                Data = DateTime.UtcNow.AddDays(-2)
            },
            new Comentario
            {
                Receita = panquecas,
                Utilizador = teste,
                Texto = "Fiz ao domingo de manhã e foi um sucesso lá em casa.",
                Data = DateTime.UtcNow.AddDays(-1)
            },
            new Comentario
            {
                Receita = bacalhauBras,
                Utilizador = admin,
                Texto = "Receita clássica e bem explicada.",
                Data = DateTime.UtcNow.AddHours(-5)
            });

        db.Favoritos.AddRange(
            new Favorito { Receita = panquecas, Utilizador = filipe },
            new Favorito { Receita = caldoVerde, Utilizador = filipe },
            new Favorito { Receita = bacalhauBras, Utilizador = teste });

        db.SaveChanges();
    }
}