namespace NoteBook.NB;

public sealed class NotebookService
{
    private readonly NotebookRepository _repository;
    private List<Contact> _contacts = new();

    public NotebookService(NotebookRepository repository)
    {
        _repository = repository;
        _contacts = _repository.GetAll();
    }

    public List<Contact> GetAll() => _contacts;

    public Contact Add(Contact contact)
    {
        _contacts.Add(contact);
        _repository.SaveAll(_contacts);
        return contact;
    }

    public Contact? Update(string id, Contact updated)
    {
        var existing = _contacts.FirstOrDefault(c => c.Id == id);
        if (existing == null) return null;

        existing.FirstName = updated.FirstName;
        existing.LastName = updated.LastName;
        existing.Phone = updated.Phone;
        existing.Email = updated.Email;
        existing.Address = updated.Address;
        existing.Birthday = updated.Birthday;
        existing.Notes = updated.Notes;

        _repository.SaveAll(_contacts);
        return existing;
    }

    public bool Delete(string id)
    {
        var contact = _contacts.FirstOrDefault(c => c.Id == id);
        if (contact == null) return false;

        _contacts.Remove(contact);
        _repository.SaveAll(_contacts);
        return true;
    }

    public List<Contact> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return _contacts;

        query = query.ToLower();
        return _contacts.Where(c =>
            c.FirstName.ToLower().Contains(query) ||
            c.LastName.ToLower().Contains(query) ||
            c.Phone.Contains(query) ||
            c.Email.ToLower().Contains(query)
        ).ToList();
    }
}