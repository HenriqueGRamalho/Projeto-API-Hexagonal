using ProjetoHexagonal.Domain;

namespace ProjetoHexagonal.Interfaces
{
    public interface IAlunoRepository
    {
        void Add(Aluno aluno);
        List<Aluno> GetAll();
        Aluno GetByEmail(string Email);
    }
}
