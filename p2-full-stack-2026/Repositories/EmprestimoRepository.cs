using p2_full_stack_2026.Data;
using p2_full_stack_2026.Entities;
using p2_full_stack_2026.Interfaces;

namespace p2_full_stack_2026.Repositories
{
    public class EmprestimoRepository : IEmprestimoRepository
    {
        private readonly ContextDB _context;

        public EmprestimoRepository(ContextDB context)
        {
            _context = context;
        }

        public EmprestimoEntity Create(EmprestimoEntity emprestimo)
        {
            _context.Emprestimos.Add(emprestimo);
            _context.SaveChanges();
            return emprestimo;
        }

        public List<EmprestimoEntity> GetAll()
        {
            var emprestimos = _context.Emprestimos.OrderBy(emprestimo => emprestimo.DataEmprestimo).ToList();
            return emprestimos;
        }

        public EmprestimoEntity GetById(int id)
        {
            var emprestimo = _context.Emprestimos.FirstOrDefault(emprestimo => emprestimo.Id == id);
            return emprestimo;
        }

        public List<EmprestimoEntity> GetByOpened()
        {
           var emprestimosAbertos = _context.Emprestimos.Where(emprestimo => emprestimo.DataDevolucao == null).ToList();
            return emprestimosAbertos;
        }

        public bool LivroTemEmprestimoAberto(int livroId)
        {
            return _context.Emprestimos.Any(emprestimo => emprestimo.LivroId == livroId && emprestimo.DataDevolucao == null);
        }

        public EmprestimoEntity Update(EmprestimoEntity emprestimo)
        {
            _context.Emprestimos.Update(emprestimo);
            _context.SaveChanges();
            return emprestimo;
        }
    }
}
