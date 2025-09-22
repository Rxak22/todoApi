namespace TodoApi
{
    public class Todo
    {
        public int id { get; set; }
        public string? title { get; set; }
        public bool isCompleted { get; set; } = false;
    }
}
