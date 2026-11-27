using Microsoft.AspNetCore.Mvc;
using Web_Homework_04.Models.Repository;
using Web_Homework_04.Models;

namespace Web_Homework_04.Controllers
{
    public class EventController : Controller
    {
        public IActionResult Index()
        {
            string welcome = "Welcome To Events List";
            ViewBag.welcome = welcome;

            string explore = "Explore Upcoming Campus Events";
            ViewData["explore"] = explore;

            EventRepository repository=new EventRepository();
            List<Event> eventList = repository.GetAllEvents();

            return View(eventList);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        public IActionResult Add(string title, string category, DateTime date,string venue)
        {
            Event newEvent = new Event();
            newEvent.Title = title;
            newEvent.Category = category;
            if (date == default(DateTime))
            {
                newEvent.Date = DateTime.Now;
            }
            else
            {
                newEvent.Date = date;
            }
            newEvent.Venue = venue;

            EventRepository eventRepository = new EventRepository();
            eventRepository.AddEvent(newEvent);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Register(string eventTitle)
        {
            
            ViewBag.EventTitle = eventTitle;
            return View();
        }

        [HttpPost]
        public IActionResult Register(string studentName, string studentEmail)
        {
            
            ViewBag.ConfirmationMessage = $"Thank you, {studentName}! You have successfully registered.'. A confirmation has been simulated to {studentEmail}.";

            return View();
        }

    }
}
