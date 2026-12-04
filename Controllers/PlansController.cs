using GymManagementSystem.Contexts;
using GymManagementSystem.Entites;
using GymManagementSystem.Repositories.Classes;
using GymManagementSystem.Repositories.Interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace GymManagementSystem.Controllers
{
    public class PlansController:Controller

    {
      
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlansController(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository
            
            )
        {
            _planRepository = planRepository;
           _membershipRepository = membershipRepository;
        }
        
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {



          var palns=await _planRepository.GetAllAsync(ct);

            var planViewModels = palns.Select(p => new PlanViewModel()
            {
                Id=p.Id,
                Name=p.Name,
                Description=p.Description,
                DurationDays=p.DurationDays,
                Price=p.Price,
                IsActive=p.IsActive



            });



            return View(planViewModels);
        } //passing plans to index view

        //create Edit Action:
        [HttpGet]

    public async Task<IActionResult> Edit(int id,CancellationToken ct=default )
        {
            //logic to open coonection with DB 
            //write it  but not here

         var plan=await  _planRepository.GetByIdAsync(id, ct);


            if(plan is null || !plan.IsActive)
            {
                //TODO : show Error Message
                return RedirectToAction(nameof(Index));
            }
            
        var flag=await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (flag)
            {

                //TODO : show Error Message
                return RedirectToAction(nameof(Index));
            }

            //plan --> casting --> EditPlanViewModel
            //Mapping

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Description=plan.Description,
                DurationDays= plan.DurationDays,
                Price= plan.Price


            };


        return  View(planViewModel);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> EditAsync(int id,EditPlanViewModel plan,CancellationToken ct=default)
        {
            //check data
            if(!ModelState.IsValid) return View(plan);//server side validation



            var planFromDB = await _planRepository.GetByIdAsync(id, ct);


            if (planFromDB is null || !planFromDB.IsActive)
            {
                //TODO : show Error Message
                return RedirectToAction(nameof(Index));
            }

            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (flag)
            {

                //TODO : show Error Message
                return RedirectToAction(nameof(Index));
            }

            //apply update

            planFromDB.Price = plan.Price;
            planFromDB.Description = plan.Description;
            planFromDB.DurationDays = plan.DurationDays;
            planFromDB.UpdateAt = DateTime.Now;

            //save changes
         var result= await  _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                //success message

                return RedirectToAction(nameof(Index));
            }



            ModelState.AddModelError(string.Empty, "failed to Edit Plan !");

            return View(plan);
        }






    }

    }

