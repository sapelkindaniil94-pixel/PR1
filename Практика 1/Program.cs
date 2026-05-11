class Program
{
    static void Main(string[] args) 
    {
        Dog dog = new Dog("Барон", "Немецкая овчарка", 4.5f);
        dog.ShowInfo();
    }
    class Dog
    {
        public string Nickname { get; set; }
        public string Breed { get; set; }
        public float Age { get; set; }

        public Dog(string nickname, string breed, float age)
        {
            Nickname = nickname;
            Breed = breed;
            Age = age;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Собака: {Nickname} ({Breed}) | Возраст: {Age} лет");
        }
    }
}