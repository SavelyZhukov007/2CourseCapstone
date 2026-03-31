namespace NoteBook.NB;

public sealed class NotebookRepository
{
    private readonly string _filePath;

    public NotebookRepository(string filePath)
    {
        _filePath = filePath;
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        if (!File.Exists(_filePath))
            File.Create(_filePath).Close();
    }

    public List<Contact> GetAll()
    {
        var contacts = new List<Contact>();
        using var stream = File.Open(_filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new BinaryReader(stream);

        while (stream.Position < stream.Length)
        {
            contacts.Add(new Contact
            {
                Id = reader.ReadString(),
                FirstName = reader.ReadString(),
                LastName = reader.ReadString(),
                Phone = reader.ReadString(),
                Email = reader.ReadString(),
                Address = reader.ReadString(),
                Birthday = reader.ReadString(),
                Notes = reader.ReadString()
            });
        }
        return contacts;
    }

    public void SaveAll(List<Contact> contacts)
    {
        using var stream = File.Open(_filePath, FileMode.Create, FileAccess.Write);
        using var writer = new BinaryWriter(stream);

        foreach (var c in contacts)
        {
            writer.Write(c.Id);
            writer.Write(c.FirstName);
            writer.Write(c.LastName);
            writer.Write(c.Phone);
            writer.Write(c.Email);
            writer.Write(c.Address);
            writer.Write(c.Birthday);
            writer.Write(c.Notes);
        }
    }
}