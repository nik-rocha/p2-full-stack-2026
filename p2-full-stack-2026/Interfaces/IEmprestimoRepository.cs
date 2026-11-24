using p2_full_stack_2026.Entities;

namespace p2_full_stack_2026.Interfaces
{
    public interface IEmprestimoRepository
    {
        public List<EmprestimoEntity> GetAll();
        public EmprestimoEntity GetById(int id);
        public List<EmprestimoEntity> GetByOpened();
        public EmprestimoEntity Create(EmprestimoEntity emprestimo);
        public EmprestimoEntity Update(EmprestimoEntity emprestimo);
        public bool LivroTemEmprestimoAberto(int livroId);
    }
}
