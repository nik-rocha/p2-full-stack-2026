using p2_full_stack_2026.DTO;
using p2_full_stack_2026.Entities;

namespace p2_full_stack_2026.Interfaces
{
    public interface IEmprestimoService
    {
        public List<EmprestimoResponse> GetAll();
        public EmprestimoResponse GetById(int id);
        public List<EmprestimoResponse> GetByOpened();
        public EmprestimoResponse Create(EmprestimoRequest emprestimo);
        public EmprestimoResponse RegistrarDevolucao(int id);
    }
}
