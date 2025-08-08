using System;
using System.Globalization;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Cadastro de Usuário ===");
        string nome = LerNome();
        int idade = LerIdade();
        string cidade = LerCidade();
        float altura = LerAltura();
        float peso = LerPeso();
        string sexo = LerSexo();
        float imc = Calculo.CalcularIMC(peso, altura);
        CategoriaIMC categoria = Calculo.InterpretarIMC(imc);

        if (imc < 0)
        {
            Console.WriteLine("Erro ao calcular IMC. Verifique os dados informados.");
            return;
        }

        ExibirDados(nome, idade, cidade, altura, peso, imc, sexo);

        string resposta;
        do
        {
            Console.Write("Você deseja receber sugestões de treino e dieta? (sim/não): ");
            resposta = Console.ReadLine().Trim().ToLower();
        if (resposta != "sim" && resposta != "não" && resposta !="nao" )
                Console.WriteLine("Resposta inválida! Por favor, digite 'sim' ou 'não'.");
        } while (resposta != "sim" && resposta != "não" && resposta !="nao");

        if (resposta == "sim")
        {
            MostrarTreinoEDieta(categoria);
        }
        else 
        {
            Console.WriteLine("Programa finalizado. Até a próxima!");
        }
    }

    static void MostrarTreinoEDieta(CategoriaIMC categoria)
    {
        switch (categoria)
        {
            case CategoriaIMC.Magreza:
                Console.WriteLine(@"🔻 CATEGORIA: Magreza severa/moderada/leve (IMC < 18,5)
🎯 Objetivo: Ganhar massa muscular (hipertrofia) e peso saudável
🍽️ Dieta base (hipercalórica, 5-6 refeições/dia):
Homens: ~3000 kcal/dia
Mulheres: ~2400 kcal/dia
Exemplo diário (ambos, ajustando porção):
Café da manhã: Ovos mexidos (3), aveia com banana e mel, leite integral
Lanche: Sanduíche natural com frango e queijo, suco natural
Almoço: Arroz, feijão, carne vermelha, salada com azeite
Lanche pré-treino: Vitamina de banana com pasta de amendoim
Pós-treino: Whey ou leite com frutas + pão com ovo
Jantar: Macarrão com frango ou atum + legumes cozidos
Ceia: Iogurte com granola ou oleaginosas");
                break;
            case CategoriaIMC.Normal:
                Console.WriteLine(@"CATEGORIA: Peso normal (IMC 18,5 a 24,9)
🎯 Objetivo: Manter peso, definir músculos, ganhar resistência
🍽️ Dieta base: Manutenção, equilibrada (~2500 kcal H / ~2000 kcal M)
Dicas:
3 refeições principais + 2 lanches
50% carboidrato, 25% proteína, 25% gorduras boas
Hidratação constante
🏋️ Treino (segunda a sexta — funcional/força)
Dia	Homens	                                           Mulheres
Segunda	Peito + tríceps + cardio HIIT	   |    Glúteos + pernas + cardio leve
Terça	Costas + bíceps + abdominal	       |    Cardio + abdomen funcional
Quarta	Pernas + panturrilha + corrida     |    leve	Pernas + panturrilha + HIIT leve
Quinta	Ombros + core	                   |    Corpo inteiro funcional
Sexta	Treino funcional + corrida leve	   |     Aulas em grupo (dança, jump, pilates)");
                break;
            case CategoriaIMC.Sobrepeso:
                Console.WriteLine(@"⚠️ CATEGORIA: Sobrepeso (25 a 29,9)
🎯 Objetivo: Perder gordura, preservar massa magra
🍽️ Dieta hipocalórica e anti-inflamatória:
Redução de açúcar, gordura saturada, frituras
Refeições: 4 a 5 bem distribuídas
Evitar jejum prolongado
Refeições base:
Café: Ovos + pão integral + café sem açúcar
Almoço: Arroz integral, legumes, frango grelhado
Lanches: Castanhas, frutas com aveia, iogurte
Jantar: Sopa leve, salada com proteína
🏋️ Treino (segunda a sexta — foco cardio e resistência)
Dia	              Homens	                                    Mulheres
Segunda	Cardio HIIT (30min) + treino leve de força	  |     Caminhada + treino leve de pernas
Terça	Circuito funcional + abdômen	              |     Dança/Zumba + abdômen
Quarta	Bicicleta + treino de costas e braços	      |     Caminhada + treino leve de membros superiores
Quinta	Crossfit leve ou escada + ombro/core	      |     HIIT leve + pilates funcional
Sexta	Corrida leve + abdominal + mobilidade	      |     Circuito funcional leve + alongamento");
                break;
            case CategoriaIMC.ObesidadeGrau1:
            case CategoriaIMC.ObesidadeGrau2:
            case CategoriaIMC.ObesidadeGrau3:
                Console.WriteLine(@"🔴 CATEGORIA: Obesidade (30 ou mais)
🎯 Objetivo: Emagrecimento com saúde + adaptação motora
🍽️ Dieta:
1800 kcal (homens) / 1500 kcal (mulheres)
Evitar ultraprocessados, refrigerantes
Comer a cada 3-4 horas, sempre com vegetais e proteínas magras
🏋️ Treino (segunda a sexta — progressivo e leve)
Dia	Homens	                                                 Mulheres
Segunda	Caminhada + treino leve de pernas	  |      Caminhada leve + treino de membros inferiores
Terça	Hidroginástica ou bike ergométrica	  |      Dança leve ou elíptico
Quarta	Alongamento + treino leve de força	  |      Pilates + funcional leve
Quinta	Caminhada + mobilidade articular	  |      Corrida leve + treino de tronco
Sexta	Yoga + circuito leve de 20 min	      |      Caminhada leve + abdominal leve");
                break;
            default:
                Console.WriteLine("Categoria desconhecida.");
                break;
        }
    }

    static void ExibirDados(string nome, int idade, string cidade, float altura, float peso, float imc, string sexo)
    {
        Console.WriteLine("\n--- Dados Cadastrados ---");
        Console.WriteLine($"Nome: {nome}");
        Console.WriteLine($"Idade: {idade}");
        Console.WriteLine($"Cidade: {cidade}");
        Console.WriteLine($"Altura: {altura.ToString(CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Peso: {peso.ToString(CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Seu imc é: {imc:F2}");
        Console.WriteLine($"Classificação: {Calculo.CategoriaIMCParaTexto(Calculo.InterpretarIMC(imc))}");
        Console.WriteLine($"Sexo: {sexo}");
    }

    static string LerNome()
    {
        string nome = "";
        do
        {
            Console.Write("Digite seu nome: ");
            nome = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(nome))
                Console.WriteLine("Nome não pode ser vazio!");
            else if (!Regex.IsMatch(nome, "^[A-Za-zÀ-ÿ ]+$"))
                Console.WriteLine("Nome inválido! Use apenas letras e espaços.");
        } while (string.IsNullOrWhiteSpace(nome) || !Regex.IsMatch(nome, "^[A-Za-zÀ-ÿ ]+$"));
        return nome;
    }

    static int LerIdade()
    {
        int idade = 0;
        bool idadeValida = false;
        do
        {
            Console.Write("Digite sua idade: ");
            string entradaIdade = Console.ReadLine() ?? "";
            if (!int.TryParse(entradaIdade, out idade) || idade <= 0)
            {
                Console.WriteLine("Idade inválida! Digite um número inteiro positivo.");
            }
            else
            {
                idadeValida = true;
            }
        } while (!idadeValida);
        return idade;
    }

    static string LerCidade()
    {
        string cidade = "";
        do
        {
            Console.Write("Digite sua cidade: ");
            cidade = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(cidade))
                Console.WriteLine("Cidade não pode ser vazia!");
            else if (!Regex.IsMatch(cidade, "^[A-Za-zÀ-ÿ ]+$"))
                Console.WriteLine("Cidade inválida! Use apenas letras e espaços.");
        } while (string.IsNullOrWhiteSpace(cidade) || !Regex.IsMatch(cidade, "^[A-Za-zÀ-ÿ ]+$"));
        return cidade;
    }

    static float LerAltura()
    {
        float altura = 0;
        bool alturaValida = false;
        do
        {
            Console.Write("Digite sua altura: ");
            string entraAltura = (Console.ReadLine() ?? "").Replace(',', '.');
            if (!float.TryParse(entraAltura, NumberStyles.Float, CultureInfo.InvariantCulture, out altura) || altura <= 0)
            {
                Console.WriteLine("Altura inválida! Digite um número positivo usando ponto ou vírgula.");
            }
            else
            {
                alturaValida = true;
            }
        } while (!alturaValida);
        return altura;
    }

    static float LerPeso()
    {
        float peso = 0;
        bool pesoValido = false;
        do
        {
            Console.Write("Digite seu peso: ");
            string entradaPeso = (Console.ReadLine() ?? "").Replace(',', '.');
            if (!float.TryParse(entradaPeso, NumberStyles.Float, CultureInfo.InvariantCulture, out peso) || peso <= 0)
            {
                Console.WriteLine("Peso inválido! Digite um número positivo usando ponto ou vírgula.");
            }
            else
            {
                pesoValido = true;
            }
        } while (!pesoValido);
        return peso;
    }

    static string LerSexo()
    {
        string sexo = "";
        do
        {
            Console.Write("Digite seu sexo (M/F): ");
            sexo = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (sexo != "M" && sexo != "F")
                Console.WriteLine("Sexo inválido! Digite M ou F.");
        } while (sexo != "M" && sexo != "F");
        return sexo;
    }
}



