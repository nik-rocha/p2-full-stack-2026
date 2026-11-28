namespace p2_full_stack_2026.DTO
{
    public class EmprestimoResponse
    {
        public int Id { get; set; }
        public int LivroId { get; set; }
        public string NomeLeitor { get; set; }
        public DateTime DataEmprestimo { get; set; }   
        public DateTime? DataDevolucao { get; set; } 
    }
}
