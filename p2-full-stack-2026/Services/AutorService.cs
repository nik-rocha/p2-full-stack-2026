using p2_full_stack_2026.DTO;
using p2_full_stack_2026.Entities;
using p2_full_stack_2026.Exceptions;
using p2_full_stack_2026.Interfaces;

namespace p2_full_stack_2026.Services
{
    public class AutorService : IAutorService
    {
        private readonly IAutorRepository _autorRepository;
            
        public AutorService(IAutorRepository autorRepository)
        {
            _autorRepository = autorRepository;
        }

        public AutorResponse Create(AutorRequest requisicao)
        {
            ValidarAtributos(requisicao);

            AutorEntity autor = new AutorEntity
            {
                Nome = requisicao.Nome.Trim(),
                Nacionalidade = requisicao.Nacionalidade.Trim()
            };

            _autorRepository.Create(autor);

            return new AutorResponse
            {
                Id = autor.Id,
                Nome = autor.Nome,
                Nacionalidade = autor.Nacionalidade
            };

        }

        public void Delete(int id)
        {
            var autor = _autorRepository.GetById(id);

            if (autor == null)
            {
                throw new NoContentException($"Autor com ID {id} não encontrado.");
            }

            bool autorTemLivros = _autorRepository.AutorTemLivros(id);

            if (autorTemLivros)
            {
                throw new BadRequestException($"O autor com ID {id} possui livros associados e não pode ser excluído.");
            }

            _autorRepository.Delete(autor);
        }

        public List<AutorResponse> GetAll()
        {
            var autores = _autorRepository.GetAll();

            return autores.Select(autor => new AutorResponse
            {
                Id = autor.Id,
                Nome = autor.Nome,
                Nacionalidade = autor.Nacionalidade
            }).ToList();
        }

        public AutorResponse GetById(int id)
        {
            var autor = _autorRepository.GetById(id);

            if (autor == null)
            {
                throw new NotFoundException($"Autor com ID {id} não encontrado.");
            }

            return new AutorResponse
            {
                Id = autor.Id,
                Nome = autor.Nome,
                Nacionalidade = autor.Nacionalidade
            };
        }

        public AutorResponse Update(int id, AutorRequest requisicao)
        {

            ValidarAtributos(requisicao);

            var autorExistente = _autorRepository.GetById(id);

            if (autorExistente == null)
            {
                throw new NotFoundException($"Autor com ID {id} não encontrado.");
            }

            autorExistente.Nome = requisicao.Nome.Trim();
            autorExistente.Nacionalidade = requisicao.Nacionalidade.Trim();

            _autorRepository.Update(autorExistente);

            return new AutorResponse
            {
                Id = autorExistente.Id,
                Nome = autorExistente.Nome,
                Nacionalidade = autorExistente.Nacionalidade
            };
        }

        private void ValidarAtributos(AutorRequest requisicao)
        {
            if (string.IsNullOrWhiteSpace(requisicao.Nome))
            {
                throw new NoContentException("O nome do autor não pode ser nulo ou vazio.");
            }

            if (string.IsNullOrWhiteSpace(requisicao.Nacionalidade))
            {
                throw new NoContentException("A nacionalidade do autor não pode ser nula ou vazia.");
            }

            string nomeCorreto = requisicao.Nome.Trim();
            string nacionalidadeCorreta = requisicao.Nacionalidade.Trim();

            if (nomeCorreto.Length > 100)
            {
                throw new BadRequestException("O nome do autor não pode ter mais de 100 caracteres.");
            }

            if (nacionalidadeCorreta.Length > 50)
            {
                throw new BadRequestException("A nacionalidade do autor não pode ter mais de 50 caracteres.");
            }
        }
    }
}
