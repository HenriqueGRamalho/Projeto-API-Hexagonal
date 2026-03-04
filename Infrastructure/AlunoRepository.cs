using ProjetoHexagonal.Domain;
using ProjetoHexagonal.Interfaces;

namespace ProjetoHexagonal.Infrastructure
{
    public class AlunoRepository : IAlunoRepository
    {
        private static List<Aluno> _alunos = new List<Aluno>();

        public void Add(Aluno aluno)
        {
            _alunos.Add(aluno);
        }
        public Aluno GetByEmail(string Email) {
            return _alunos.FirstOrDefault(a => a.Email == Email);
        }

        public List<Aluno> GetAll() { 
            return _alunos; 
        }
    }
}
