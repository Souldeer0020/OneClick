namespace OneClickBusiness.VM
{
    public class DropDownVM<T>
    {
        public T Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }

    public class TableAvailability
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public bool IsNotAvailable { get; set; }
        public bool IsPrinted { get; set; }

    }
}
