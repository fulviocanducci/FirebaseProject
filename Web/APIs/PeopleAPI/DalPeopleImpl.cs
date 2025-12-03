using Supabase;
using Web.Models;

namespace Web.APIs.PeopleAPI
{
    public abstract class DalPeopleImpl(Client client) : DalBase<People>(client)
    {
    }
}
