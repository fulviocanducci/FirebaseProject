using Refit;
using Web.Models;
namespace Web.APIs.PeopleAPI
{
    public interface IPeopleService
    {
        [Get("/rest/v1/people")]
        Task<IEnumerable<People>> GetAsync();

        [Get("/rest/v1/people")]
        Task<IEnumerable<People>> GetAsync(string id);

        [Post("/rest/v1/people")]
        Task<People> CreateAsync(object people);

        [Put("/rest/v1/people/{id}")]
        Task<People> UpdateAsync(int id, string name, string email);

        [Delete("/rest/v1/people/{id}")]
        Task<bool> DeleteAsync(int id);
    }
}