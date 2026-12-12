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
            ModelState.AddModelError(nameof(guest.DOB),"DOB not be in future!");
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

    [HttpGet]
    public IActionResult Edit(int id){
        Guest? guest = _repo.GetById(id);
        if(guest==null){
            return NotFound();
        }
        return View(guest);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(Guest guest){
        if(guest.DOB > DateTime.Today){
            ModelState.AddModelError(nameof(guest.DOB),"DOB not be in future!");
        }

        if(ModelState.IsValid && _repo.EmailExistsForOtherGuest(guest.Email,guest.Id)){
            ModelState.AddModelError(nameof(guest.Email),"This Email is Already Exists!");
        }

        if(!ModelState.IsValid){
            return View(guest);
        }

        bool update = _repo.Update(guest);
        if(!update){
            return NotFound();
        }
        TempData["Success"] = "Guest Updated Successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id){
        Guest? guest = _repo.GetById(id);
        if(guest==null){
            return NotFound();
        }
        return View(guest);
    }

    [HttpPost,ActionName("Delete")]
    public IActionResult DeleteGuest(int id){
        bool Deleted = _repo.Delete(id);
        if(!Deleted){
            return NotFound();
        }
        TempData["Success"] = "Guest Deleted Successfully";
        return RedirectToAction(nameof(Index));
    }
}