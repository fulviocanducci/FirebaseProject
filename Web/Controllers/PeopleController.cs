using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Web.APIs.PeopleAPI;
using Web.Models;

namespace Web.Controllers
{
    public class PeopleController : Controller
    {
        private readonly DalPeopleImpl _dalPeopleImpl;

        public PeopleController(DalPeopleImpl dalPeopleImpl)
        {
            _dalPeopleImpl = dalPeopleImpl ?? throw new ArgumentNullException(nameof(dalPeopleImpl));
        }

        public async Task<ActionResult> Index()
        {
            var result = await _dalPeopleImpl.ListAsync(x => x.Name, Supabase.Postgrest.Constants.Ordering.Ascending);
            return View(result);
        }

        //// GET: PeopleController/Details/5
        //public async Task<ActionResult> Details(int id)
        //{
        //    //var result = await _peopleService.GetAsync($"eq.{id}");
        //    //if (result is not null) return View(result.FirstOrDefault());
        //    //return RedirectToAction(nameof(Index));
        //}

        // GET: PeopleController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PeopleController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(People people)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (people.CreatedAt is null)
                    {
                        people.SetCreatedAt();
                    }
                    await _dalPeopleImpl.CreateAsync(people);
                    return RedirectToAction(nameof(Edit), new { people.Id });
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PeopleController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            People? model = await _dalPeopleImpl.GetAsync(id);
            if (model is not null)
            {
                return View("Create", model);
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: PeopleController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(People people)
        {
            try
            {
                People? model = await _dalPeopleImpl.GetAsync(people.Id);
                if (model is not null && ModelState.IsValid)
                {
                    model.Name = people.Name;
                    model.Email = people.Email;
                    if (model.CreatedAt is null)
                    {
                        model.SetCreatedAt();
                    }
                    await _dalPeopleImpl.UpdateAsync(model);
                    return RedirectToAction(nameof(Edit), new { people.Id });
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View("Create", people);
            }
        }

        // GET: PeopleController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PeopleController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
