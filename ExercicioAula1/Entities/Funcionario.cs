using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioAula1.Entities
{
    public class Funcionario
    {
        public Guid IdFuncionario { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public DateTime DataAdmissao { get; set; } = DateTime.Now;
        public string Cargo { get; set; } = string.Empty;
        public decimal Salario { get; set; } = 0.0m;

    }
}
