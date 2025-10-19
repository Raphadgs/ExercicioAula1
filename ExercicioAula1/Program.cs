
using ExercicioAula1.Entities;
using ExercicioAula1.Reporitories;

Console.WriteLine("\n***CADASTRO DE FUNCIOÁRIO***");
Console.WriteLine("\nEntre com os dados do Funcionário:\n");

//Criando um objeto da classe Funcionario
var funcionario = new Funcionario();

Console.Write("Nome...............: ");
funcionario.Nome = Console.ReadLine() ?? string.Empty;
Console.Write("CPF................: ");
funcionario.Cpf = Console.ReadLine() ?? string.Empty;
Console.Write("Matrícula.........: ");
funcionario.Matricula = Console.ReadLine() ?? string.Empty;
Console.Write("Cargo..........:");
funcionario.Cargo = Console.ReadLine() ?? string.Empty;
Console.Write("Salário...........: ");
funcionario.Salario = decimal.Parse(Console.ReadLine());

//Imprimindo os dados do funcionário
Console.WriteLine("\n***DADOS DO FUNCIONÁRIO***\n");
Console.WriteLine($"ID Funcionário....: {funcionario.IdFuncionario}");
Console.WriteLine($"Nome..............: {funcionario.Nome}");
Console.WriteLine($"CPF...............: {funcionario.Cpf}");
Console.WriteLine($"Matrícula.........: {funcionario.Matricula}");
Console.WriteLine($"Data Admissão....: {funcionario.DataAdmissao}");
Console.WriteLine($"Cargo.............: {funcionario.Cargo}");
Console.WriteLine($"Salário...........: {funcionario.Salario:C}");

//Gravando o funcionário no arquivo funcionarios.txt
var funcionarioRepository = new FuncionarioRepository();
funcionarioRepository.Exportar(funcionario);

//Pausar o prompt
Console.ReadKey();

