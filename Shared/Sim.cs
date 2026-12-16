namespace Shared
{
    public class Sim : IDomainObject
    {
        /// <summary>
        /// Айди сима (он уникален для каждого)
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Имя сима
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Возраст сима
        /// </summary>
        public int Age { get; set; }
        /// <summary>
        /// Секс сима ехехех
        /// </summary>
        public string Sex { get; set; }


        /// <summary>
        /// Пустой конструктор (нужен для Dapper и EF).
        /// </summary>
        public Sim() { }


        /// <summary>
        /// Конструктор для сима
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="age"></param>
        /// <param name="sex"></param>


        public Sim(int id, string name, int age, string sex)
        {
            Id = id;
            Name = name;
            Age = age;
            Sex = sex;
        }

        public override string ToString()
        {
            return $"Id: {Id}, {Name} — {Sex} ({Age} лет)";
        }
    }
}