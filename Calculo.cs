public enum CategoriaIMC
{
    Magreza,
    Normal,
    Sobrepeso,
    ObesidadeGrau1,
    ObesidadeGrau2,
    ObesidadeGrau3,
}




class Calculo
{


    public static float CalcularIMC(float peso, float altura)
    {
        try
        {
            if (peso <= 0 || altura <= 0)
                throw new ArgumentException("Peso e altura devem ser maiores que zero.");

            return peso / (altura * altura);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao calcular IMC: {ex.Message}");
            return -1; // Retorna -1 em caso de erro
        }
    }

    public static CategoriaIMC InterpretarIMC(float imc)
    {
        if (imc < 18.5f)
            return CategoriaIMC.Magreza;
        else if (imc < 25f)
            return CategoriaIMC.Normal;
        else if (imc < 30f)
            return CategoriaIMC.Sobrepeso;
        else if (imc < 35f)
            return CategoriaIMC.ObesidadeGrau1;
        else if (imc < 40f)
            return CategoriaIMC.ObesidadeGrau2;
        else
            return CategoriaIMC.ObesidadeGrau3;
    }



    public static string CategoriaIMCParaTexto(CategoriaIMC categoria)
    {

        switch (categoria)
        {
            case CategoriaIMC.Magreza: return "magreza";
            case CategoriaIMC.Normal: return "normal";
            case CategoriaIMC.Sobrepeso: return "sobrepeso";
            case CategoriaIMC.ObesidadeGrau1: return "obesidade (grau 1)";
            case CategoriaIMC.ObesidadeGrau2: return "obesidade (grau 2)";
            case CategoriaIMC.ObesidadeGrau3: return "obesidade (grau 3)";
            default: return "categoria desconhecida";
        }


    }

}