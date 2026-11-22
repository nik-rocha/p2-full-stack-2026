using p2_full_stack_2026.DTO;

namespace p2_full_stack_2026.Interfaces
{
    public interface ILivroService
    {
        public List<LivroResposta> GetAll();

        public LivroResposta GetByAuthorId(int autorId);

        public LivroResposta GetById(int id);

        public LivroResposta Create(LivroRequisicao requisicao);

        public LivroResposta Update(int id, LivroRequisicao requisicao);

        public void Delete(int id);
    }
}
