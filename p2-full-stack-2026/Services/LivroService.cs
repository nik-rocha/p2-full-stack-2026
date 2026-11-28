using p2_full_stack_2026.DTO;
using p2_full_stack_2026.Entities;
using p2_full_stack_2026.Exceptions;
using p2_full_stack_2026.Interfaces;
using p2_full_stack_2026.Repositories;

namespace p2_full_stack_2026.Services
{
    public class LivroService : ILivroService
    {
        private readonly ILivroRepository _livroRepository;

        public LivroService(ILivroRepository livroRepository)
        {
            _livroRepository = livroRepository;
        }

        public LivroResponse Create(LivroRequest requisicao)
        {
            ValidarAtributos(requisicao);

            LivroEntity livro = new LivroEntity
            {
                Titulo = requisicao.Titulo.Trim(),
                ISBN = requisicao.ISBN.Trim(),
                AnoPublicacao = requisicao.AnoPublicacao,
                AutorId = requisicao.AutorId
            };

            _livroRepository.Create(livro);

            return new LivroResponse
            {
                Id = livro.Id,
                Titulo = livro.Titulo,
                ISBN = livro.ISBN,
                AnoPublicacao = livro.AnoPublicacao,
                AutorId = livro.AutorId
            };
        }

        public void Delete(int id)
        {
            var livro = _livroRepository.GetById(id);

            if (livro == null)
            {
                throw new NoContentException($"Livro com ID {id} não encontrado.");
            }

            bool livroTemEmprestimos = _livroRepository.LivroTemEmprestimos(id);

            if (livroTemEmprestimos)
            {
                throw new BadRequestException($"O livro com ID {id} possui empréstimos associados e não pode ser excluído.");
            }

            _livroRepository.Delete(livro);
        }

        public List<LivroResponse> GetAll()
        {
            var livros = _livroRepository.GetAll();

            return livros.Select(livro => new LivroResponse
            {
                Id = livro.Id,
                Titulo = livro.Titulo,
                ISBN = livro.ISBN,
                AnoPublicacao = livro.AnoPublicacao,
                AutorId = livro.AutorId
            }).ToList();
        }

        public LivroResponse GetByAuthorId(int autorId)
        {
            throw new NotImplementedException();
        }

        public LivroResponse GetById(int id)
        {
            var livro = _livroRepository.GetById(id);

            if (livro == null)
            {
                throw new NotFoundException($"Livro com ID {id} não encontrado.");
            }

            return new LivroResponse
            {
                Id = livro.Id,
                Titulo = livro.Titulo,
                ISBN = livro.ISBN,
                AnoPublicacao = livro.AnoPublicacao,
                AutorId = livro.AutorId
            };
        }

        public LivroResponse Update(int id, LivroRequest requisicao)
        {

            ValidarAtributos(requisicao);

            var livroExistente = _livroRepository.GetById(id);

            if (livroExistente == null)
            {
                throw new NotFoundException($"Livro com ID {id} não encontrado.");
            }

            livroExistente.Titulo = requisicao.Titulo.Trim();
            livroExistente.ISBN = requisicao.ISBN.Trim();

            _livroRepository.Update(livroExistente);

            return new LivroResponse
            {
                Id = livroExistente.Id,
                Titulo = livroExistente.Titulo,
                ISBN = livroExistente.ISBN,
                AnoPublicacao = livroExistente.AnoPublicacao,
                AutorId = livroExistente.AutorId
            };
        }

        private void ValidarAtributos(LivroRequest requisicao)
        {
            if (string.IsNullOrWhiteSpace(requisicao.Titulo))
            {
                throw new NoContentException("O título do livro não pode estar vazio.");
            }

            if (string.IsNullOrWhiteSpace(requisicao.ISBN))
            {
                throw new NoContentException("O ISBN do livro não pode estar vazio.");
            }

            string tituloCorreto = requisicao.Titulo.Trim();
            string ISBNCorreto = requisicao.ISBN.Trim();

            if (tituloCorreto.Length > 150)
            {
                throw new BadRequestException("O título do livro não pode ter mais de 150 caracteres.");
            }

            if (ISBNCorreto.Length > 13)
            {
                throw new BadRequestException("O ISBN do livro não pode ter mais de 13 caracteres.");
            }
        }
    }
}