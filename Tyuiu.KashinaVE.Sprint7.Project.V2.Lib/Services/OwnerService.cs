using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Models;

namespace Tyuiu.KashinaVE.Sprint7.Project.V2.Lib.Services
{
    public class OwnerService
    {
        private readonly DataService dataService;

        public OwnerService(DataService dataService)
        {
            this.dataService = dataService
                ?? throw new ArgumentNullException(nameof(dataService));
        }

        public List<Owner> GetAll()
        {
            return dataService.ReadOwners();
        }

        public Owner GetById(int id)
        {
            return GetAll().FirstOrDefault(x => x.Id == id);
        }

        public List<Owner> Search(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return GetAll();

            string query = searchText.Trim().ToLowerInvariant();

            return GetAll()
                .Where(x =>
                    x.FullName.ToLowerInvariant().Contains(query) ||
                    x.Address.ToLowerInvariant().Contains(query) ||
                    x.Phone.ToLowerInvariant().Contains(query) ||
                    x.Id.ToString().Contains(query))
                .ToList();
        }

        public void Add(Owner owner)
        {
            ValidateOwner(owner);

            List<Owner> owners = GetAll();

            if (owners.Any(x => x.Id == owner.Id))
                throw new InvalidOperationException(
                    "Владелец с таким номером уже существует.");

            owners.Add(owner);
            dataService.SaveOwners(owners);
        }

        public void Update(Owner owner)
        {
            ValidateOwner(owner);

            List<Owner> owners = GetAll();
            int index = owners.FindIndex(x => x.Id == owner.Id);

            if (index == -1)
                throw new InvalidOperationException(
                    "Владелец не найден.");

            owners[index] = owner;
            dataService.SaveOwners(owners);
        }

        public void Delete(int id)
        {
            List<Owner> owners = GetAll();

            Owner owner = owners.FirstOrDefault(x => x.Id == id);

            if (owner == null)
                throw new InvalidOperationException(
                    "Владелец не найден.");

            bool hasStores = dataService.ReadStores()
                .Any(x => x.OwnerId == id);

            if (hasStores)
                throw new InvalidOperationException(
                    "Нельзя удалить владельца, к которому привязаны магазины.");

            owners.Remove(owner);
            dataService.SaveOwners(owners);
        }

        private void ValidateOwner(Owner owner)
        {
            if (owner == null)
                throw new ArgumentNullException(nameof(owner));

            if (owner.Id <= 0)
                throw new ArgumentException(
                    "Номер владельца должен быть положительным.");

            if (string.IsNullOrWhiteSpace(owner.FullName))
                throw new ArgumentException(
                    "Необходимо указать ФИО владельца.");

            if (string.IsNullOrWhiteSpace(owner.Address))
                throw new ArgumentException(
                    "Необходимо указать адрес владельца.");

            if (string.IsNullOrWhiteSpace(owner.Phone))
                throw new ArgumentException(
                    "Необходимо указать телефон владельца.");

            if (owner.Capital < 0)
                throw new ArgumentException(
                    "Капитал не может быть отрицательным.");
        }
    }
}

