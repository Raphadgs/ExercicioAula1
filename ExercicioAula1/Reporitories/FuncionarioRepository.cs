using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using ExercicioAula1.Entities;

namespace ExercicioAula1.Reporitories
{
    public class FuncionarioRepository
    {
        // Receber objeto classe Funcionario e salvar em um arquivo de texto chamado funcionarios.txt

        public void Exportar(Funcionario funcionario)
        {
            // Criando arquivo TXT
            var streamWriter = new StreamWriter("C:\\windows\\temp\\funcionarios.txt", true);

            // Escrevendo no arquivo TXT

            streamWriter.WriteLine("******fUNCIONÁRIO******");
            streamWriter.WriteLine(funcionario.IdFuncionario);
            streamWriter.WriteLine(funcionario.Nome);
            streamWriter.WriteLine(funcionario.Cpf);
            streamWriter.WriteLine(funcionario.Matricula);
            streamWriter.WriteLine(funcionario.DataAdmissao);
            streamWriter.WriteLine(funcionario.Cargo);
            streamWriter.WriteLine(funcionario.Salario);
            streamWriter.WriteLine("---------------------------");

        // Fechando o arquivo TXT
        streamWriter.Close();
        }
    }
}
