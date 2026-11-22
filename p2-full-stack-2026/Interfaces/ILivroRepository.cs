using p2_full_stack_2026.Entities;

namespace p2_full_stack_2026.Interfaces
{
    public interface ILivroRepository
    {
        public List<LivroEntity> GetAll();
        public LivroEntity GetById(int id);
        public LivroEntity Create(LivroEntity livro);
        public LivroEntity Update(LivroEntity livro);
        public void Delete(LivroEntity livro);
        public bool LivroTemEmprestimos(int id);
    }
}
