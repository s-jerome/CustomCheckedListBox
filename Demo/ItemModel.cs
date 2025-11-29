namespace Demo
{
    internal class ItemModel
    {
        public String Name { get; set; }
        public Color Color { get; set; }

        public ItemModel(String name, Color color)
        {
            Name = name;
            Color = color;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}