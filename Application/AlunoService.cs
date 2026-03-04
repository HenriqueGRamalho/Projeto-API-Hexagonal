using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProjetoHexagonal.API;
using ProjetoHexagonal.Domain;
using ProjetoHexagonal.Interfaces;

namespace ProjetoHexagonal.Application
{
    public class AlunoService
    {
        private readonly IAlunoRepository _repository;

        public AlunoService(IAlunoRepository repository)
        {
            _repository = repository;
        }

        public void Matricular(string FirstName, string Email)
        {
            if (string.IsNullOrEmpty(FirstName))
            {
                throw new ArgumentNullException("Nome obrigatorio.");
            }
            if (FirstName.Length > 50)
            {
                throw new ArgumentException("O nome nao deve possuir mais que 50 caracteres.");
            }
            if (!Email.EndsWith("@faculdade.edu"))
            {
                throw new ArgumentException("O Email deve terminar com '@faculdade.edu'.");
            }

            var validacao = _repository.GetByEmail(Email);
            if (validacao != null)
            {
                throw new ArgumentException("Email ja existente.");

                
            } 
            var aluno = new Aluno{
                    FirstName = FirstName,
                    Email = Email,
                };

                _repository.Add(aluno);           
        }


        public List<Aluno> Listar()
        {
            return _repository.GetAll();
        }

        public async Task<Aluno> GetByEmail(string Email)
        {
            var aluno = _repository.GetByEmail(Email);
            return aluno;
        }
    }
}
