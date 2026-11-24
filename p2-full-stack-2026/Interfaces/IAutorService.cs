
using p2_full_stack_2026.DTO;

namespace p2_full_stack_2026.Interfaces
{
    public interface IAutorService
    {
        public List<AutorResponse> GetAll();

        public AutorResponse GetById(int id);

        public AutorResponse Create(AutorRequest requisicao);

        public AutorResponse Update(int id, AutorRequest requisicao);

        public void Delete(int id);
    }
}
