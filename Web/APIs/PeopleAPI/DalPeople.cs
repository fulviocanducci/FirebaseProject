using Supabase;
namespace Web.APIs.PeopleAPI
{
    public class DalPeople(Client client) : DalPeopleImpl(client)
    {
    }
}
