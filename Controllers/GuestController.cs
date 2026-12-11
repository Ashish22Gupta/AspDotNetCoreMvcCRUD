using AspDotNetCoreMvcCRUD.Data;
using AspDotNetCoreMvcCRUD.Models;
using Microsoft.AspNetCore.Mvc;
namespace AspDotNetCoreMvcCRUD.Controllers;
public class GuestController: Controller{
    private readonly GuestRepository _repo;
    public GuestController(GuestRepository repo){
        _repo = repo;
    }
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(Guest guest){
        if(guest.DOB > DateTime.Today){
            ModelState.AddModelError(nameof(guest.DOB),"DOB noe be in future!");
        }

        if(ModelState.IsValid && _repo.EmailExists(guest.Email)){
            ModelState.AddModelError(nameof(guest.Email),"This Email is Already Exists!");
        }

        if(!ModelState.IsValid){
            return View(guest);
        }

        _repo.Add(guest);
        TempData["Success"] = "User Registered Successfully";
        return RedirectToAction(nameof(Register));
    }

    [HttpGet]
    public IActionResult Index(){
        List<Guest> guests = _repo.GetAll();
        return View(guests);
    }
}