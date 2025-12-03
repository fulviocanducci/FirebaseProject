using Supabase.Postgrest;
using Supabase.Postgrest.Models;
using Supabase.Postgrest.Responses;
using System.Linq.Expressions;
namespace Web.APIs.PeopleAPI
{
    public abstract class DalBase<T> where T : BaseModel, new()
    {
        protected Supabase.Client? _client;
        protected Table<T> _table;

        public DalBase(Supabase.Client client)
        {
            _client = client;
            ThrowIfClientIsNull();
            _table = (Table<T>)_client.From<T>();
        }

        protected internal void ThrowIfClientIsNull()
        {
            if (_client is null)
            {
                throw new ArgumentNullException(nameof(_client));
            }
        }

        protected internal void ThrowIfTableIsNull()
        {
            if (_table is null)
            {
                throw new InvalidOperationException("Could not get the table from Supabase client.");
            }
        }

        public async Task<List<T>> ListAsync(Expression<Func<T, object>>? order = null, Constants.Ordering ordering = Constants.Ordering.Ascending)
        {
            ThrowIfTableIsNull();
            ModeledResponse<T>? response = order switch
            {
                not null => await _table!.Order(order, ordering).Get(),
                _ => await _table!.Get(),
            };
            return (response is null) ? [] : [.. response.Models];
        }

        public async Task<T?> CreateAsync(T item)
        {
            ThrowIfTableIsNull();
            ModeledResponse<T>? response = await _table!.Insert(item);
            return response?.Model;
        }

        public async Task<T?> UpdateAsync(T item)
        {
            ThrowIfTableIsNull();
            ModeledResponse<T>? response = await _table!.Update(item);
            return response?.Model;
        }

        public async Task<bool> DeleteAsync(T item)
        {
            ThrowIfTableIsNull();
            ModeledResponse<T>? response = await _table!.Delete(item);
            return response is not null;
        }

        public async Task<T?> GetAsync<Tkey>(Tkey id)
        {
            ThrowIfTableIsNull();
            ModeledResponse<T>? response = await _table!.Filter("id", Constants.Operator.Equals, id).Get();
            return (response is not null && response.Models.Count != 0) ? response!.Model : null;
        }
    }
}
