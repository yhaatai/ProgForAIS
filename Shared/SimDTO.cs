namespace Shared
{
    /// <summary>
    /// DTO для передачи данных о симе между Presenter и View
    /// Короче в будущем будет в Sim не только поля но и бизнес логика и тд 
    /// Поэтому нам нужен SimDTO который хранит только основные поля 
    /// </summary>
    public class SimDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Sex { get; set; }

        public SimDto() { }

        /// <summary>
        /// Конструктор из настоящего сима.
        /// </summary>
        public SimDto(Sim sim)
        {
            Id = sim.Id;
            Name = sim.Name;
            Age = sim.Age;
            Sex = sim.Sex;
        }
    }
}