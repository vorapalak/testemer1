namespace Mas.Common.Database.Model
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class MasMongoDbCollectionAttribute : Attribute
    {
        public string Name { get; private set; }

        public MasMongoDbCollectionAttribute(string name)
        {
            Name = name;
        }
    }
}