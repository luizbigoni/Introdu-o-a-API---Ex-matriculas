namespace ExemploMatricula.Entidades
{
    public class Matricula
    {
        public int Id { get; set; }
        public Aluno? Aluno { get; set; }
        public Disciplina? Disciplina { get; set; }
    }
}
