using PersonalInfoCRUD.Data;
using PersonalInfoCRUD.Models;
using System.Collections.Generic;

namespace PersonalInfoCRUD.Services
{
    public class PersonalInfoService
    {
        private readonly DatabaseHelper _dbHelper = new DatabaseHelper();

        public void AddPersonalInfo(PersonalInfo person)
        {
            _dbHelper.Add(person);
        }

        public List<PersonalInfo> GetAllPersonalInfo()
        {
            return _dbHelper.GetAll();
        }

        public void UpdatePersonalInfo(PersonalInfo person)
        {
            _dbHelper.Update(person);
        }

        public void DeletePersonalInfo(int id)
        {
            _dbHelper.Delete(id);
        }
    }
}
