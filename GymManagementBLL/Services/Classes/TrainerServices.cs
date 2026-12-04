using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModel;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace GymManagementBLL.Services.Classes
{
    internal class TrainerServices : ITrainerServices
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {
                if (IsEmailExists(createdTrainer.Email) || IsPhoneExists(createdTrainer.Phone)) return false;

                var trainer = new Trainer()
                {
                    Name = createdTrainer.Name,
                    Phone = createdTrainer.Phone,
                    Gender = createdTrainer.Gender,
                    Email = createdTrainer.Email,
                    Specialities = createdTrainer.Specialities,
                    DateOfBirth = createdTrainer.DateOfBirth,
                    Address = new Address()
                    {
                        BuildingNumber = createdTrainer.BuildingNumber,
                        Street = createdTrainer.Street,
                        City = createdTrainer.City
                    }

                };

                _unitOfWork.GetRpository<Trainer>().Add(trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var Trainers = _unitOfWork.GetRpository<Trainer>().GetAll();
            if (Trainers is null || !Trainers.Any()) return [];

            var trainerViewModels = Trainers.Select(X => new TrainerViewModel
            {
                Id = X.Id,
                Name = X.Name,
                Phone = X.Phone,
                Email = X.Email,
                Gender = X.Gender,

            });
            return trainerViewModels;
        }

        

        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {
            var trainer = _unitOfWork.GetRpository<Trainer>().GetById(trainerId);
            if (trainer is null) return null;

            var viewModel = new TrainerViewModel()
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Phone = trainer.Phone,
                Email = trainer.Email,
                Gender = trainer.Gender,
                DateOfBirth = trainer.DateOfBirth,
                Specialities = trainer.Specialities,
                Address = $"{trainer.Address.BuildingNumber}, {trainer.Address.Street}, {trainer.Address.City}",
            };
            return viewModel;
        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int trainerId)
        {
            var trainer = _unitOfWork.GetRpository<Trainer>().GetById(trainerId);
            if (trainer is null) return null;

            var viewModel = new TrainerToUpdateViewModel()
            {
                Name = trainer.Name,
                Phone = trainer.Phone,
                Email = trainer.Email,
                Gender = trainer.Gender,
                DateOfBirth = trainer.DateOfBirth,
                Specialities = trainer.Specialities,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City
            };
            return viewModel;
        }

        public bool RemoveTrainer(int trainerId)
        {
            var trainerRepo = _unitOfWork.GetRpository<Trainer>();
            var sessionRepo = _unitOfWork.GetRpository<Session>();
            var trainer = _unitOfWork.GetRpository<Trainer>().GetById(trainerId);
            if (trainer is null) return false;
            var HasActiveSessions = _unitOfWork.GetRpository<Session>().GetAll(x => x.TrainerId == trainerId && x.EndTime > DateTime.Now).Any();
            if (HasActiveSessions) return false; 

            var Sessions = sessionRepo.GetAll(x => x.TrainerId == trainerId);
            try 
            {
                if(Sessions.Any())
                {
                    foreach (var session in Sessions)
                    {
                        sessionRepo.Delete(session);
                    }
                }
                trainerRepo.Delete(trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch 
            {
                return false;
            }

        }

        public bool UpdateTrainerDetails(int id, TrainerToUpdateViewModel updatedTrainer)
        {
            try
            {
                if (IsPhoneExists(updatedTrainer.Phone) || IsEmailExists(updatedTrainer.Email)) return false;
                var trainer = _unitOfWork.GetRpository<Trainer>().GetById(id);
                if (trainer is null) return false;
                trainer.Email = updatedTrainer.Email;
                trainer.Phone = updatedTrainer.Phone;
                trainer.Address.BuildingNumber = updatedTrainer.BuildingNumber;
                trainer.Address.Street = updatedTrainer.Street;
                trainer.Address.City = updatedTrainer.City;
                trainer.Specialities = updatedTrainer.Specialities;

                _unitOfWork.GetRpository<Trainer>().Update(trainer);

                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;

            }
        }

        // Helper Method

        private bool IsPhoneExists(string phone)
        {
            return _unitOfWork.GetRpository<Trainer>().GetAll(x => x.Phone == phone).Any();
        }

        private bool IsEmailExists(string email)
        {
            return _unitOfWork.GetRpository<Trainer>().GetAll(x => x.Email == email).Any();
        }
    }
}
