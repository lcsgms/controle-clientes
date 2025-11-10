using controle_Clientes;

Console.WriteLine("Informar nome: ");
string nome = Console.ReadLine();

Console.WriteLine("Informar endereço: ");
string endereco = Console.ReadLine();

Console.WriteLine("Pessoa física (f) ou jurídica (j)?: ");
string tipo = Console.ReadLine().Trim().ToLower();

if (tipo == "f")
{
    PessoaFisica pf = new PessoaFisica()
    {
        nome = nome,
        endereco = endereco,
    };

    Console.WriteLine("Informar o CPF: ");
    pf.cpf = Console.ReadLine();

    Console.WriteLine("Informar o RG: ");
    pf.rg = Console.ReadLine();

    Console.WriteLine("Informar o valor de compra: ");
    float valor = float.Parse(Console.ReadLine());

    pf.Pagar_Imposto(valor);

    Console.WriteLine("\n------------- Pessoa Física -------------");
    Console.WriteLine($"Nome: {pf.nome}");
    Console.WriteLine($"Endereço: {pf.endereco}");
    Console.WriteLine($"CPF: {pf.cpf}");
    Console.WriteLine($"RG: {pf.rg}");
    Console.WriteLine($"Valor de compra: {pf.valor:C}");
    Console.WriteLine($"Imposto: {pf.valorImposto:C}");
    Console.WriteLine($"Total a pagar: {pf.total:C}");
}
else if (tipo == "j")
{
    PessoaJuridica pj = new PessoaJuridica()
    {
        nome = nome,
        endereco = endereco,
    };

    Console.WriteLine("Informar o CNPJ: ");
    pj.cnpj = Console.ReadLine();

    Console.WriteLine("Informar o IE: ");
    pj.ie = Console.ReadLine();

    Console.WriteLine("Informar o valor de compra: ");
    float valor = float.Parse(Console.ReadLine());

    pj.Pagar_Imposto(valor);

    Console.WriteLine("\n------------- Pessoa Jurídica -------------");
    Console.WriteLine($"Nome: {pj.nome}");
    Console.WriteLine($"Endereço: {pj.endereco}");
    Console.WriteLine($"CNPJ: {pj.cnpj}");
    Console.WriteLine($"IE: {pj.ie}");
    Console.WriteLine($"Valor de compra: {pj.valor:C}");
    Console.WriteLine($"Imposto: {pj.valorImposto:C}");
    Console.WriteLine($"Total a pagar: {pj.total:C}");
}
else
{
    Console.WriteLine("Tipo inválido! Use 'f' para física ou 'j' para jurídica.");
}

