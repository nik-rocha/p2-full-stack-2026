using p2_full_stack_2026.DTO;

namespace p2_full_stack_2026.Interfaces
{
    public interface ILivroService
    {
        public List<LivroResponse> GetAll();

        public LivroResponse GetByAuthorId(int autorId);

        public LivroResponse GetById(int id);

        public LivroResponse Create(LivroRequest requisicao);

        public LivroResponse Update(int id, LivroRequest requisicao);

        public void Delete(int id);
    }
}
