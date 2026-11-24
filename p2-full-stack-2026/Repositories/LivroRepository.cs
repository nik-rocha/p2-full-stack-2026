using p2_full_stack_2026.Data;
using p2_full_stack_2026.Entities;
using p2_full_stack_2026.Interfaces;

namespace p2_full_stack_2026.Repositories
{
    public class LivroRepository : ILivroRepository
    {
        private readonly ContextDB _context;

        public LivroRepository(ContextDB context)
        {
            _context = context;
        }

        public bool LivroTemEmprestimos(int id)
        {
            var emprestimoLivro = _context.Emprestimos.Any(emprestimo => emprestimo.LivroId == id);
            return emprestimoLivro;
        }

        public LivroEntity Create(LivroEntity livro)
        {
            _context.Livros.Add(livro);
            _context.SaveChanges();
            return livro;
        }

        public void Delete(LivroEntity livro)
        {
            _context.Livros.Remove(livro);
            _context.SaveChanges();
        }

        public List<LivroEntity> GetAll()
        {
            var livros = _context.Livros.OrderBy(livro => livro.Titulo).ToList();
            return livros;
        }

        public LivroEntity GetById(int id)
        {
            var livro = _context.Livros.FirstOrDefault(livro => livro.Id == id);
            return livro;
        }

        public LivroEntity Update(LivroEntity livro)
        {
            _context.Livros.Update(livro);
            _context.SaveChanges();
            return livro;
        }
    }
}
