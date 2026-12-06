using HotelManagement.Data;
using HotelManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Controllers;
public class GuestController:Controller{
    private readonly GuestRepository _repo;
    public GuestController(GuestRepository repo){
        _repo=repo;
    }

    [HttpGet]
    public IActionResult Register()=>View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(Guest guest){
        if(guest.DOB > DateTime.Today){
            ModelState.AddModelError(nameof(guest.DOB),"Date of Birth");
        }

        if(ModelState.IsValid && _repo.EmailExists(guest.Email)){
            ModelState.AddModelError(nameof(guest.Email),"This email is already Register");
        }

        if(!ModelState.IsValid){
            return View(guest);
        }

        _repo.Add(guest);
        TempData["Success"] = "Registeration Suucessfull!";
        return RedirectToAction(nameof(Register));
    }

    [HttpGet]
    public IActionResult Index(){
        List<Guest> guests = _repo.GetAll();
        return View(guests);
    }
}