using p2_full_stack_2026.DTO;
using p2_full_stack_2026.Entities;
using p2_full_stack_2026.Exceptions;
using p2_full_stack_2026.Interfaces;
using p2_full_stack_2026.Repositories;

namespace p2_full_stack_2026.Services
{
    public class EmprestimoService : IEmprestimoService
    {
        private readonly IEmprestimoRepository _emprestimoRepository;

        public EmprestimoService(IEmprestimoRepository emprestimoRepository)
        {
            _emprestimoRepository = emprestimoRepository;
        }

        public EmprestimoResponse Create(EmprestimoRequest emprestimo)
        {
            ValidarAtributos(emprestimo);

            EmprestimoEntity novoEmprestimo = new EmprestimoEntity
            {
                LivroId = emprestimo.LivroId,
                NomeLeitor = emprestimo.NomeLeitor.Trim(),
                DataEmprestimo = DateTime.Now,
                DataDevolucao = null
            };
            _emprestimoRepository.Create(novoEmprestimo);

            return new EmprestimoResponse
            {
                Id = novoEmprestimo.Id,
                NomeLeitor = novoEmprestimo.NomeLeitor,
                DataEmprestimo = novoEmprestimo.DataEmprestimo,
                DataDevolucao = novoEmprestimo.DataDevolucao
            };
        }

        public List<EmprestimoResponse> GetAll()
        {
            var emprestimos = _emprestimoRepository.GetAll();

            return emprestimos.Select(e => new EmprestimoResponse
            {
                Id = e.Id,
                LivroId = e.LivroId,
                NomeLeitor = e.NomeLeitor,
                DataEmprestimo = e.DataEmprestimo,
                DataDevolucao = e.DataDevolucao
            }).ToList();
        }

        public EmprestimoResponse GetById(int id)
        {
            var emprestimo = _emprestimoRepository.GetById(id);

            if (emprestimo == null)
            {
                throw new NoContentException($"Empréstimo com ID {id} não encontrado.");
            }

            return new EmprestimoResponse
            {
                Id = emprestimo.Id,
                LivroId = emprestimo.LivroId,
                NomeLeitor = emprestimo.NomeLeitor,
                DataEmprestimo = emprestimo.DataEmprestimo,
                DataDevolucao = emprestimo.DataDevolucao
            };
        }

        public List<EmprestimoResponse> GetByOpened()
        {
            var emprestimosAbertos = _emprestimoRepository.GetByOpened();

            if (emprestimosAbertos == null || !emprestimosAbertos.Any())
            {
                throw new NoContentException("Não há empréstimos abertos.");
            }
            
            return emprestimosAbertos.Select(e => new EmprestimoResponse
            {
                Id = e.Id,
                LivroId = e.LivroId,
                NomeLeitor = e.NomeLeitor,
                DataEmprestimo = e.DataEmprestimo,
                DataDevolucao = e.DataDevolucao
            }).ToList();
        }

        public EmprestimoResponse RegistrarDevolucao(int id)
        {
            var emprestimo = _emprestimoRepository.GetById(id);

            if (emprestimo == null)
            {
                throw new NoContentException($"Empréstimo com ID {id} não encontrado.");
            }

            if (emprestimo.DataDevolucao != null)
            {
                throw new BadRequestException($"O empréstimo com ID {id} já foi devolvido.");
            }

            emprestimo.DataDevolucao = DateTime.Now;
            _emprestimoRepository.Update(emprestimo);

            return new EmprestimoResponse
            {
                Id = emprestimo.Id,
                LivroId = emprestimo.LivroId,
                NomeLeitor = emprestimo.NomeLeitor,
                DataEmprestimo = emprestimo.DataEmprestimo,
                DataDevolucao = emprestimo.DataDevolucao
            };
        }

        private void ValidarAtributos(EmprestimoRequest requisicao)
        {
            if (string.IsNullOrWhiteSpace(requisicao.NomeLeitor))
            {
                throw new NoContentException("O nome do leitor não pode ser nulo ou vazio.");
            }

            if (requisicao.NomeLeitor.Trim().Length > 100)
            {
                throw new NoContentException("O nome do leitor deve ter no máximo 100 caracteres.");
            }
        }
    }
}
